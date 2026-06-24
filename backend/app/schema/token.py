from __future__ import annotations

from pydantic import BaseModel

from app.enums.role import Role


class Token(BaseModel):
    access_token: str
    token_type: str = "bearer"


class TokenData(BaseModel):
    """Decoded contents of a JWT access token."""

    user_id: int
    role: Role | None = None
