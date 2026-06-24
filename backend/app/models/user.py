from __future__ import annotations

from datetime import datetime

from sqlalchemy import DateTime, Enum, Integer, String, func
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base
from app.enums.active_status import ActiveStatus
from app.enums.role import Role
from app.enums.verification_status import VerificationStatus


class User(Base):
    __tablename__ = "users"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    first_name: Mapped[str] = mapped_column(String(255))
    last_name: Mapped[str] = mapped_column(String(255))
    postal_code: Mapped[int | None] = mapped_column(Integer, nullable=True)
    phone: Mapped[str | None] = mapped_column(String(50), nullable=True)
    email: Mapped[str] = mapped_column(String(255), unique=True, index=True)
    hashed_password: Mapped[str] = mapped_column(String(255))
    role: Mapped[Role] = mapped_column(Enum(Role), default=Role.student)
    is_active: Mapped[ActiveStatus] = mapped_column(
        Enum(ActiveStatus), default=ActiveStatus.active
    )
    is_verified: Mapped[VerificationStatus] = mapped_column(
        Enum(VerificationStatus), default=VerificationStatus.not_verified
    )
    created_at: Mapped[datetime] = mapped_column(DateTime, server_default=func.now())
    updated_at: Mapped[datetime] = mapped_column(
        DateTime, server_default=func.now(), onupdate=func.now()
    )

    # Relationships
    confirmation_codes: Mapped[list["ConfirmationCode"]] = relationship(
        back_populates="user"
    )
    courses: Mapped[list["Course"]] = relationship(back_populates="author")
    comments: Mapped[list["Comment"]] = relationship(back_populates="user")
    documents: Mapped[list["Document"]] = relationship(back_populates="user")
    progress: Mapped[list["Progress"]] = relationship(back_populates="user")
    subscriptions: Mapped[list["Subscription"]] = relationship(back_populates="user")
    user_notifications: Mapped[list["UserNotification"]] = relationship(back_populates="user")
    book_enrollments: Mapped[list["BookEnrollment"]] = relationship(back_populates="user")
    task_submissions: Mapped[list["TaskSubmission"]] = relationship(back_populates="user")

    task_corrections: Mapped[list["TaskCorrection"]] = relationship(
        back_populates="corrector", foreign_keys="TaskCorrection.corrected_by"
    )
    payments: Mapped[list["Payment"]] = relationship(
        back_populates="user", foreign_keys="Payment.user_id"
    )
    reviewed_payments: Mapped[list["Payment"]] = relationship(
        back_populates="reviewer", foreign_keys="Payment.reviewed_by"
    )
    reviewed_subscription_payments: Mapped[list["SubscriptionPayment"]] = relationship(
        back_populates="reviewer", foreign_keys="SubscriptionPayment.reviewd_by_id"
    )
