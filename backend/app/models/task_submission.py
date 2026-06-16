from __future__ import annotations

from datetime import datetime

from sqlalchemy import DateTime, Enum, ForeignKey, Integer, Text, func
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base
from app.enums.task_status import TaskStatus


class TaskSubmission(Base):
    __tablename__ = "task_submission"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    user_id: Mapped[int] = mapped_column(ForeignKey("users.id"))
    task_id: Mapped[int] = mapped_column(ForeignKey("task.id"))
    file_url: Mapped[str | None] = mapped_column(Text, nullable=True)
    submit_at: Mapped[datetime] = mapped_column(DateTime, server_default=func.now())
    status: Mapped[TaskStatus] = mapped_column(Enum(TaskStatus), default=TaskStatus.pending)

    user: Mapped["User"] = relationship(back_populates="task_submissions")
    task: Mapped["Task"] = relationship(back_populates="submissions")
    correction: Mapped["TaskCorrection | None"] = relationship(
        back_populates="submission", uselist=False
    )
