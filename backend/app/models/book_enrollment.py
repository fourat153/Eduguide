from __future__ import annotations

from sqlalchemy import Enum, ForeignKey, Index, Integer, text
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base
from app.enums.book_enrollment_status import BookEnrollmentStatus
from app.models.user import User


class BookEnrollment(Base):
    __tablename__ = "book_enrollment"
    # UNIQUE(user_id, book_id) WHERE status <> 'refused'
    __table_args__ = (
        Index(
            "uq_book_enrollment_active",
            "user_id",
            "book_id",
            unique=True,
            postgresql_where=text("status <> 'refused'"),
        ),
    )

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    payment_id: Mapped[int | None] = mapped_column(ForeignKey("payment.id"), nullable=True)
    user_id: Mapped[int] = mapped_column(ForeignKey("users.id"))
    book_id: Mapped[int] = mapped_column(ForeignKey("books.id"))
    status: Mapped[BookEnrollmentStatus] = mapped_column(
        Enum(BookEnrollmentStatus), default=BookEnrollmentStatus.pending
    )

    user: Mapped["User"] = relationship(back_populates="book_enrollments")
    book: Mapped["Book"] = relationship(back_populates="enrollments")
    payment: Mapped["Payment | None"] = relationship(back_populates="book_enrollments")
