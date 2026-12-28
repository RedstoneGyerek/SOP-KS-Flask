from unittest.mock import Mock, patch

from app import create_app
from app.models import Organizer, db


def make_app(api_token: str = "test-secret"):
    return create_app(
        {
            "TESTING": True,
            "API_TOKEN": api_token,
            "SQLALCHEMY_DATABASE_URI": (
                "postgresql+psycopg://events:events@localhost:5432/events"
            ),
        }
    )


def test_docs_and_openapi_are_available():
    client = make_app().test_client()

    docs_response = client.get("/docs")
    spec_response = client.get("/openapi.yaml")

    assert docs_response.status_code == 200
    assert b"swagger-ui" in docs_response.data
    assert spec_response.status_code == 200
    assert b"openapi: 3.0.3" in spec_response.data


def test_event_writes_require_bearer_token():
    response = make_app().test_client().post(
        "/events",
        json={"title": "Unauthorised"},
    )

    assert response.status_code == 401
    assert response.json == {"error": "Érvényes Bearer-token szükséges."}
    assert response.headers["WWW-Authenticate"] == "Bearer"


def test_auth_endpoint_verifies_bearer_token():
    client = make_app().test_client()

    valid_response = client.get(
        "/auth",
        headers={"Authorization": "Bearer test-secret"},
    )
    invalid_response = client.get(
        "/auth",
        headers={"Authorization": "Bearer wrong-token"},
    )

    assert valid_response.status_code == 200
    assert valid_response.json == {"authenticated": True}
    assert invalid_response.status_code == 401


def test_event_writes_are_disabled_when_token_is_not_configured():
    response = make_app(api_token="").test_client().delete("/events/1")

    assert response.status_code == 503
    assert "API_TOKEN" in response.json["error"]


def test_authenticated_create_validates_input_before_database_access():
    response = make_app().test_client().post(
        "/events",
        headers={"Authorization": "Bearer test-secret"},
        json={"title": "Missing required fields"},
    )

    assert response.status_code == 400
    assert "Hiányzó kötelező mező" in response.json["error"]


def test_authenticated_create_rejects_an_invalid_time_range_before_database_access():
    response = make_app().test_client().post(
        "/events",
        headers={"Authorization": "Bearer test-secret"},
        json={
            "organizer_code": "ORG001",
            "title": "Invalid event",
            "event_date": "2026-10-15",
            "start_time": "12:00",
            "end_time": "12:00",
            "event_type": "egyetemi",
        },
    )

    assert response.status_code == 400
    assert "kezdési időnek" in response.json["error"]


def test_sqlite_database_configuration_is_rejected():
    import pytest

    with pytest.raises(RuntimeError, match="PostgreSQL vagy MySQL/MariaDB"):
        create_app(
            {
                "TESTING": True,
                "API_TOKEN": "test-secret",
                "SQLALCHEMY_DATABASE_URI": "sqlite:///:memory:",
            }
        )


def test_mysql_database_configuration_is_accepted():
    app = create_app(
        {
            "TESTING": True,
            "API_TOKEN": "test-secret",
            "SQLALCHEMY_DATABASE_URI": (
                "mysql+pymysql://root:@127.0.0.1:3306/events?charset=utf8mb4"
            ),
        }
    )

    assert app.config["SQLALCHEMY_DATABASE_URI"].startswith("mysql+pymysql://")


def test_init_db_inserts_default_organizers_without_duplicates():
    app = make_app()

    with (
        patch.object(db, "create_all") as create_all,
        patch.object(
            db.session,
            "get",
            side_effect=[None, None],
        ),
        patch.object(db.session, "add") as add,
        patch.object(db.session, "commit") as commit,
    ):
        result = app.test_cli_runner().invoke(args=["init-db"])

    assert result.exit_code == 0
    create_all.assert_called_once()
    commit.assert_called_once()
    assert add.call_count == 2
    organizers = [call.args[0] for call in add.call_args_list]
    assert [
        (organizer.organizer_code, organizer.name, organizer.contact_email)
        for organizer in organizers
    ] == [
        ("ORG001", "Gipsz Jakab", "gj@example.com"),
        ("ORG002", "Hallgatói Önkormányzat", "hok@example.com"),
    ]


def test_init_db_does_not_duplicate_existing_organizers():
    app = make_app()

    with (
        patch.object(db, "create_all"),
        patch.object(db.session, "get", side_effect=[object(), object()]),
        patch.object(db.session, "add") as add,
        patch.object(db.session, "commit") as commit,
    ):
        result = app.test_cli_runner().invoke(args=["init-db"])

    assert result.exit_code == 0
    add.assert_not_called()
    commit.assert_called_once()


def test_organizer_list_returns_contact_email():
    app = make_app()
    organizer = Organizer(
        organizer_code="ORG001",
        name="Informatikai Kar",
        contact_email="informatika@example.com",
    )

    scalars_result = Mock()
    scalars_result.all.return_value = [organizer]
    with patch.object(db.session, "scalars", return_value=scalars_result):
        response = app.test_client().get("/organizers")

    assert response.status_code == 200
    assert response.json == [
        {
            "organizer_code": "ORG001",
            "name": "Informatikai Kar",
            "contact_email": "informatika@example.com",
        }
    ]
