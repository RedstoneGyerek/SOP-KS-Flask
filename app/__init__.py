from __future__ import annotations

import hmac
import os
import re
from datetime import date, time
from functools import wraps
from pathlib import Path
from typing import Any, Callable, TypeVar, cast

from dotenv import load_dotenv
from flask import Flask, current_app, jsonify, render_template, request, send_from_directory
from werkzeug.exceptions import HTTPException
from sqlalchemy.exc import IntegrityError, SQLAlchemyError

from .models import Event, Organizer, db



F = TypeVar("F", bound=Callable[..., Any])
EVENT_FIELDS = {
    "organizer_code",
    "title",
    "event_date",
    "start_time",
    "end_time",
    "event_type",
    "description",
}
REQUIRED_EVENT_FIELDS = EVENT_FIELDS - {"description"}



def _parse_date(value: Any, field: str) -> date:
    if not isinstance(value, str):
        raise ValueError(f"A(z) {field} mezőnek YYYY-MM-DD formátumú dátumnak kell lennie.")
    try:
        parsed = date.fromisoformat(value)
    except ValueError as error:
        raise ValueError(f"A(z) {field} mezőnek YYYY-MM-DD formátumú dátumnak kell lennie.") from error
    if parsed.isoformat() != value:
        raise ValueError(f"A(z) {field} mezőnek YYYY-MM-DD formátumú dátumnak kell lennie.")
    return parsed

def _parse_time(value: Any, field: str) -> time:
    if not isinstance(value, str) or not re.fullmatch(
        r"\d{2}:\d{2}(?::\d{2})?", value
    ):
        raise ValueError(f"A(z) {field} mezőnek HH:MM vagy HH:MM:SS formátumú időnek kell lennie.")
    try:
        return time.fromisoformat(value)
    except ValueError as error:
        raise ValueError(f"A(z) {field} mezőnek HH:MM vagy HH:MM:SS formátumú időnek kell lennie.") from error



def _parse_event_payload(payload: Any, *, partial: bool = False) -> dict[str, Any]:
    if not isinstance(payload, dict):
        raise ValueError("A kérés törzsének JSON objektumnak kell lennie.")

    unknown_fields = set(payload) - EVENT_FIELDS
    if unknown_fields:
        raise ValueError(f"Ismeretlen mező(k): {', '.join(sorted(unknown_fields))}.")

    if not partial:
        missing_fields = REQUIRED_EVENT_FIELDS - set(payload)
        if missing_fields:
            raise ValueError(f"Hiányzó kötelező mező(k): {', '.join(sorted(missing_fields))}.")
    elif not payload:
        raise ValueError("A módosításhoz legalább egy mezőt meg kell adni.")

    parsed: dict[str, Any] = {}
    max_lengths = {"organizer_code": 30, "title": 200, "event_type": 100}
    for field in ("organizer_code", "title", "event_type", "description"):
        if field not in payload:
            continue
        value = payload[field]
        if field == "description" and value is None:
            parsed[field] = ""
            continue
        if not isinstance(value, str) or (field != "description" and not value.strip()):
            raise ValueError(f"A(z) {field} mezőnek nem üres szövegnek kell lennie.")
        value = value.strip()
        if field in max_lengths and len(value) > max_lengths[field]:
            raise ValueError(f"A(z) {field} mező legfeljebb {max_lengths[field]} karakter lehet.")
        parsed[field] = value

    if "event_date" in payload:
        parsed["event_date"] = _parse_date(payload["event_date"], "event_date")
    if "start_time" in payload:
        parsed["start_time"] = _parse_time(payload["start_time"], "start_time")
    if "end_time" in payload:
        parsed["end_time"] = _parse_time(payload["end_time"], "end_time")

    if not partial and "description" not in payload:
        parsed["description"] = ""
    return parsed



def _event_json(event: Event) -> dict[str, Any]:
    return {
        "event_id": event.event_id,
        "organizer_code": event.organizer_code,
        "title": event.title,
        "event_date": event.event_date.isoformat(),
        "start_time": event.start_time.isoformat(timespec="auto"),
        "end_time": event.end_time.isoformat(timespec="auto"),
        "event_type": event.event_type,
        "description": event.description,
    }

def _organizer_json(organizer: Organizer) -> dict[str, Any]:
    return {
        "organizer_code": organizer.organizer_code,
        "name": organizer.name,
        "contact_email": organizer.contact_email,
    }



def _authorized(view: F) -> F:
    @wraps(view)
    def wrapped(*args: Any, **kwargs: Any) -> Any:
        expected_token = current_app.config["API_TOKEN"]
        if not expected_token:
            return jsonify(error="A módosító műveletekhez az API_TOKEN nincs beállítva."), 503

        authorization = request.headers.get("Authorization", "")
        scheme, separator, provided_token = authorization.partition(" ")
        if (
            not separator
            or scheme.lower() != "bearer"
            or not hmac.compare_digest(provided_token, expected_token)
        ):
            response = jsonify(error="Érvényes Bearer-token szükséges.")
            response.status_code = 401
            response.headers["WWW-Authenticate"] = "Bearer"
            return response

        return view(*args, **kwargs)

    return cast(F, wrapped)



def _organizer_exists(organizer_code: str) -> bool:
    return db.session.get(Organizer, organizer_code) is not None

def _event_exists(event_id: int) -> bool:
    return db.session.get(Event, event_id) is not None



def create_app(test_config: dict[str, Any] | None = None) -> Flask:
    load_dotenv(Path(__file__).resolve().parent.parent / ".env")
    app = Flask(__name__)
    app.config.from_mapping(
        SQLALCHEMY_DATABASE_URI=(
            os.environ.get(
                "DATABASE_URL",
                "mysql+pymysql://root:@127.0.0.1:3306/events?charset=utf8mb4",
            )
        ),
        SQLALCHEMY_TRACK_MODIFICATIONS=False,
        API_TOKEN=os.environ.get("API_TOKEN", ""),
    )
    if test_config:
        app.config.update(test_config)
    if not app.config["SQLALCHEMY_DATABASE_URI"].startswith(
        ("postgresql://", "postgresql+psycopg://", "mysql+pymysql://")
    ):
        raise RuntimeError(
            "Az alkalmazás PostgreSQL vagy MySQL/MariaDB adatbázist támogat; SQLite nem használható."
        )



    db.init_app(app)


    @app.get("/docs")
    def docs() -> str:
        return render_template("docs.html")


    @app.get("/openapi.yaml")
    def openapi_spec() -> Any:
        return send_from_directory(app.root_path, "openapi.yaml", mimetype="application/yaml")

    @app.get("/auth")
    @_authorized
    def verify_token() -> Any:
        return jsonify(authenticated=True)


    @app.get("/events")
    def list_events() -> Any:
        query = db.select(Event)
        date_value = request.args.get("date")
        if date_value is not None:
            try:
                event_date = _parse_date(date_value, "date")
            except ValueError as error:
                return jsonify(error=str(error)), 400
            query = query.where(Event.event_date == event_date)
        events = db.session.scalars(
            query.order_by(Event.event_date, Event.start_time, Event.event_id)
        ).all()
        return jsonify([_event_json(event) for event in events])


    @app.post("/events")
    @_authorized
    def create_event() -> Any:
        try:
            values = _parse_event_payload(request.get_json())
        except ValueError as error:
            return jsonify(error=str(error)), 400
        if values["start_time"] >= values["end_time"]:
            return jsonify(error="A kezdési időnek meg kell előznie a befejezési időt."), 400
        if not _organizer_exists(values["organizer_code"]):
            return jsonify(error="A megadott szervező nem található."), 404
        if _event_exists(values["event_id"]):
            return jsonify(error="Már létezik esemény ezzel a kóddal."), 409

        event = Event(**values)
        db.session.add(event)
        try:
            db.session.commit()
        except IntegrityError:
            db.session.rollback()
            return jsonify(error="Az esemény adatai sértik az adatbázis-korlátozásokat."), 409
        return jsonify(_event_json(event)), 201


    @app.get("/events/<int:event_id>")
    def get_event(event_id: int) -> Any:
        event = db.session.get(Event, event_id)
        if event is None:
            return jsonify(error="Az esemény nem található."), 404
        return jsonify(_event_json(event))


    @app.put("/events/<int:event_id>")
    @_authorized
    def replace_event(event_id: int) -> Any:
        event = db.session.get(Event, event_id)
        if event is None:
            return jsonify(error="Az esemény nem található."), 404
        try:
            values = _parse_event_payload(request.get_json())
        except ValueError as error:
            return jsonify(error=str(error)), 400
        if values["start_time"] >= values["end_time"]:
            return jsonify(error="A kezdési időnek meg kell előznie a befejezési időt."), 400
        if not _organizer_exists(values["organizer_code"]):
            return jsonify(error="A megadott szervező nem található."), 404
        for field, value in values.items():
            setattr(event, field, value)
        try:
            db.session.commit()
        except IntegrityError:
            db.session.rollback()
            return jsonify(error="Az esemény adatai sértik az adatbázis-korlátozásokat."), 409
        return jsonify(_event_json(event))


    @app.patch("/events/<int:event_id>")
    @_authorized
    def update_event(event_id: int) -> Any:
        event = db.session.get(Event, event_id)
        if event is None:
            return jsonify(error="Az esemény nem található."), 404
        try:
            values = _parse_event_payload(request.get_json(), partial=True)
        except ValueError as error:
            return jsonify(error=str(error)), 400
        organizer_code = values.get("organizer_code", event.organizer_code)
        start_time = values.get("start_time", event.start_time)
        end_time = values.get("end_time", event.end_time)
        if start_time >= end_time:
            return jsonify(error="A kezdési időnek meg kell előznie a befejezési időt."), 400
        if "organizer_code" in values and not _organizer_exists(organizer_code):
            return jsonify(error="A megadott szervező nem található."), 404
        for field, value in values.items():
            setattr(event, field, value)
        try:
            db.session.commit()
        except IntegrityError:
            db.session.rollback()
            return jsonify(error="Az esemény adatai sértik az adatbázis-korlátozásokat."), 409
        return jsonify(_event_json(event))


    @app.delete("/events/<int:event_id>")
    @_authorized
    def delete_event(event_id: int) -> Any:
        event = db.session.get(Event, event_id)
        if event is None:
            return jsonify(error="Az esemény nem található."), 404
        db.session.delete(event)
        db.session.commit()
        return jsonify(message="Az esemény törölve.", event_id=event_id)


    @app.get("/organizers")
    def list_organizers() -> Any:
        query = db.select(Organizer)
        return jsonify([_organizer_json(organizer) for organizer in db.session.scalars(query).all()])


    @app.get("/organizers/<string:organizer_code>/events")
    def list_organizer_events(organizer_code: str) -> Any:
        if not _organizer_exists(organizer_code):
            return jsonify(error="A szervező nem található."), 404
        query = db.select(Event).where(Event.organizer_code == organizer_code)
        date_value = request.args.get("date")
        if date_value is not None:
            try:
                event_date = _parse_date(date_value, "date")
            except ValueError as error:
                return jsonify(error=str(error)), 400
            query = query.where(Event.event_date == event_date)
        events = db.session.scalars(
            query.order_by(Event.event_date, Event.start_time, Event.event_id)
        ).all()
        return jsonify([_event_json(event) for event in events])


    @app.errorhandler(HTTPException)
    def handle_http_error(error: HTTPException) -> Any:
        return jsonify(error=error.description), error.code

    @app.errorhandler(SQLAlchemyError)
    def handle_database_error(error: SQLAlchemyError) -> Any:
        app.logger.error("Database operation failed: %s", error, exc_info=True)
        return jsonify(error="Adatbázis-hiba történt."), 500

    @app.errorhandler(Exception)
    def handle_unexpected_error(error: Exception) -> Any:
        app.logger.error("Unhandled API error: %s", error, exc_info=True)
        return jsonify(error="Váratlan szerverhiba történt."), 500


    def create_tables_and_seed_organizers() -> None:
        db.create_all()
        default_organizers = (
            {
                "organizer_code": "ORG001",
                "name": "Gipsz Jakab",
                "contact_email": "gj@example.com",
            },
            {
                "organizer_code": "ORG002",
                "name": "Hallgatói Önkormányzat",
                "contact_email": "hok@example.com",
            },
        )
        for organizer_data in default_organizers:
            organizer_code = organizer_data["organizer_code"]
            if db.session.get(Organizer, organizer_code) is None:
                db.session.add(Organizer(**organizer_data))
        db.session.commit()


    @app.cli.command("init-db")
    def init_db() -> None:
        """Create the database tables and insert default organizers."""
        with app.app_context():
            create_tables_and_seed_organizers()
        print("Az adatbázistáblák és az alap szervezők létrehozva.")

    return app
