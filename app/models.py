from __future__ import annotations

from flask_sqlalchemy import SQLAlchemy
from sqlalchemy import CheckConstraint, Index

db = SQLAlchemy()


class Organizer(db.Model):
    __tablename__ = "organizers"

    organizer_code = db.Column(db.String(30), primary_key=True)
    name = db.Column(db.String(200), nullable=False)
    contact_email = db.Column(db.String(254), nullable=False)
    events = db.relationship("Event", back_populates="organizer")


class Event(db.Model):
    __tablename__ = "events"
    __table_args__ = (
        CheckConstraint("start_time < end_time", name="ck_events_time_order"),
        Index("ix_events_date_start", "event_date", "start_time"),
    )

    event_id = db.Column(db.Integer, primary_key=True, autoincrement=True)
    organizer_code = db.Column(
        db.String(30),
        db.ForeignKey("organizers.organizer_code", ondelete="RESTRICT"),
        nullable=False,
    )
    title = db.Column(db.String(200), nullable=False)
    event_date = db.Column(db.Date, nullable=False)
    start_time = db.Column(db.Time, nullable=False)
    end_time = db.Column(db.Time, nullable=False)
    event_type = db.Column(db.String(100), nullable=False)
    description = db.Column(db.Text, nullable=False, default="")
    organizer = db.relationship("Organizer", back_populates="events")
