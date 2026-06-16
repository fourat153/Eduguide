from __future__ import annotations

from sqlalchemy import Enum, ForeignKey, Integer
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base
from app.enums.notification_status import NotificationStatus


class UserNotification(Base):
    __tablename__ = "user_notification"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    user_id: Mapped[int] = mapped_column(ForeignKey("users.id"))
    notification_id: Mapped[int] = mapped_column(ForeignKey("notification.id"))
    status: Mapped[NotificationStatus] = mapped_column(
        Enum(NotificationStatus), default=NotificationStatus.not_seen
    )

    user: Mapped["User"] = relationship(back_populates="user_notifications")
    notification: Mapped["Notification"] = relationship(back_populates="user_notifications")
