from __future__ import annotations

from datetime import datetime
from decimal import Decimal

from sqlalchemy import DateTime, Integer, Numeric, String, Text, func
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base


class SubscriptionPlan(Base):
    __tablename__ = "subscription_plan"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    duration_days: Mapped[int] = mapped_column(Integer)
    # name: enum values not defined in the ERD -> stored as string for now.
    name: Mapped[str] = mapped_column(String(100))
    price: Mapped[Decimal] = mapped_column(Numeric(10, 2))
    created_at: Mapped[datetime] = mapped_column(DateTime(timezone=True), server_default=func.now())
    description: Mapped[str | None] = mapped_column(Text, nullable=True)
    title: Mapped[str | None] = mapped_column(String(255), nullable=True)

    subscriptions: Mapped[list["Subscription"]] = relationship(back_populates="plan")
    course_accesses: Mapped[list["CoursePlanAccess"]] = relationship(back_populates="plan")
