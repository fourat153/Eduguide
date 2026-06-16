from __future__ import annotations

from datetime import datetime

from sqlalchemy import DateTime, ForeignKey, Integer, Text, func
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base


class TaskCorrection(Base):
    __tablename__ = "task_correction"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    task_submission_id: Mapped[int] = mapped_column(ForeignKey("task_submission.id"))
    corrected_by: Mapped[int] = mapped_column(ForeignKey("users.id"))
    correction_url: Mapped[str | None] = mapped_column(Text, nullable=True)
    feedback: Mapped[str | None] = mapped_column(Text, nullable=True)
    corrected_at: Mapped[datetime] = mapped_column(
        DateTime(timezone=True), server_default=func.now()
    )

    submission: Mapped["TaskSubmission"] = relationship(back_populates="correction")
    corrector: Mapped["User"] = relationship(
        back_populates="task_corrections", foreign_keys=[corrected_by]
    )
