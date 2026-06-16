from __future__ import annotations

from sqlalchemy import ForeignKey, Integer, UniqueConstraint
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base


class CoursePlanAccess(Base):
    __tablename__ = "course_plan_access"
    __table_args__ = (
        UniqueConstraint("course_id", "subscription_plan_id", name="uq_course_plan_access"),
    )

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    course_id: Mapped[int] = mapped_column(ForeignKey("courses.id"))
    subscription_plan_id: Mapped[int] = mapped_column(ForeignKey("subscription_plan.id"))

    course: Mapped["Course"] = relationship(back_populates="plan_accesses")
    plan: Mapped["SubscriptionPlan"] = relationship(back_populates="course_accesses")
