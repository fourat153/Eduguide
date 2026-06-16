from __future__ import annotations

from datetime import date

from sqlalchemy import Date, Integer, String, func
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base


class Notification(Base):
    __tablename__ = "notification"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    # entity_id / entity_type form a polymorphic reference (no FK constraint).
    entity_id: Mapped[int | None] = mapped_column(Integer, nullable=True)
    entity_type: Mapped[str | None] = mapped_column(String(100), nullable=True)
    created_on: Mapped[date] = mapped_column(Date, server_default=func.now())

    user_notifications: Mapped[list["UserNotification"]] = relationship(
        back_populates="notification"
    )
