from __future__ import annotations

from datetime import datetime

from pydantic import BaseModel, ConfigDict, EmailStr, Field, field_validator

from app.enums.active_status import ActiveStatus
from app.enums.role import Role
from app.enums.verification_status import VerificationStatus


class UserBase(BaseModel):
    first_name: str = Field(min_length=1, max_length=255)
    last_name: str = Field(min_length=1, max_length=255)
    email: EmailStr
    phone: str | None = Field(default=None, max_length=50)
    postal_code: int | None = None


class UserCreate(UserBase):
    """Sign-up payload. Only ``student`` and ``teacher`` can self-register."""

    password: str = Field(min_length=8, max_length=128)
    confirm_password: str = Field(min_length=8, max_length=128)
    role: Role = Role.student

    @field_validator("role")
    @classmethod
    def reject_admin_self_signup(cls, value: Role) -> Role:
        if value == Role.admin:
            raise ValueError("Cannot self-register as admin.")
        return value


class UserOut(BaseModel):
    """Standard API envelope used across the app (carries status + message)."""

    model_config = ConfigDict(from_attributes=True)

    id: int | None = None
    first_name: str | None = None
    last_name: str | None = None
    email: EmailStr | None = None
    phone: str | None = None
    postal_code: int | None = None
    role: Role | None = None
    is_active: ActiveStatus | None = None
    is_verified: VerificationStatus | None = None
    created_at: datetime | None = None

    status_code: int | None = None
    message: str | None = None
