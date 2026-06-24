from __future__ import annotations

from datetime import datetime

from pydantic import BaseModel, ConfigDict, EmailStr

from app.enums.code_status import CodeStatus


class ConfirmationCodeCreate(BaseModel):
    user_id: int
    email: EmailStr
    code: str
    status: CodeStatus = CodeStatus.pending
    expires_at: datetime


class ConfirmationCodeOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    status_code: int | None = None
    message: str | None = None
