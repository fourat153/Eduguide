from __future__ import annotations

from sqlalchemy import Enum, ForeignKey, Integer, String, Text
from sqlalchemy.orm import Mapped, mapped_column, relationship

from app.database import Base
from app.enums.preview_status import PreviewStatus


class Lesson(Base):
    __tablename__ = "lesson"

    id: Mapped[int] = mapped_column(Integer, primary_key=True)
    course_id: Mapped[int] = mapped_column(ForeignKey("courses.id"))
    title: Mapped[str] = mapped_column(String(255))
    content: Mapped[str | None] = mapped_column(Text, nullable=True)
    sort_order: Mapped[int | None] = mapped_column(Integer, nullable=True)
    duration: Mapped[int | None] = mapped_column(Integer, nullable=True)
    is_preview: Mapped[PreviewStatus] = mapped_column(
        Enum(PreviewStatus), default=PreviewStatus.is_not_preview
    )

    course: Mapped["Course"] = relationship(back_populates="lessons")
    tasks: Mapped[list["Task"]] = relationship(back_populates="lesson")
    progress: Mapped[list["Progress"]] = relationship(back_populates="lesson")
