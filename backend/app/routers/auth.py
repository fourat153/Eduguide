from datetime import datetime, timezone

from fastapi import APIRouter, Depends, HTTPException, status
from fastapi.security import OAuth2PasswordRequestForm
from sqlalchemy.orm import Session

from app import models
from app.database import get_db
from app.enums.code_status import CodeStatus
from app.enums.verification_status import VerificationStatus
from app.schema.confirmation_code import ConfirmationCodeOut
from app.schema.token import Token
from app.utils import oauth2
from app.utils.security import verify_password

router = APIRouter(prefix="/auth", tags=["auth"])


@router.post("/login", response_model=Token, status_code=status.HTTP_200_OK)
def login(
    credentials: OAuth2PasswordRequestForm = Depends(),
    db: Session = Depends(get_db),
):
    # OAuth2PasswordRequestForm exposes the email under ``username``.
    user = db.query(models.User).filter(models.User.email == credentials.username).first()
    if not user or not verify_password(credentials.password, user.hashed_password):
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Invalid credentials",
        )

    if user.is_verified != VerificationStatus.verified:
        raise HTTPException(
            status_code=status.HTTP_403_FORBIDDEN,
            detail="Account not verified. Please confirm your email.",
        )

    access_token = oauth2.create_access_token(
        {"user_id": user.id, "role": user.role.value}
    )
    return Token(access_token=access_token)


@router.get(
    "/verify-account",
    response_model=ConfirmationCodeOut,
    status_code=status.HTTP_200_OK,
)
def verify_account(code: str, db: Session = Depends(get_db)):
    confirmation = (
        db.query(models.ConfirmationCode)
        .filter(models.ConfirmationCode.code == code)
        .first()
    )
    if not confirmation:
        return ConfirmationCodeOut(
            status_code=status.HTTP_404_NOT_FOUND,
            message="Invalid confirmation code",
        )

    if confirmation.status != CodeStatus.pending:
        return ConfirmationCodeOut(
            status_code=status.HTTP_400_BAD_REQUEST,
            message="This confirmation code has already been used.",
        )

    expires_at = confirmation.expires_at
    if expires_at.tzinfo is None:
        expires_at = expires_at.replace(tzinfo=timezone.utc)
    if expires_at < datetime.now(timezone.utc):
        confirmation.status = CodeStatus.expired
        db.commit()
        return ConfirmationCodeOut(
            status_code=status.HTTP_400_BAD_REQUEST,
            message="This confirmation code has expired.",
        )

    user = (
        db.query(models.User)
        .filter(models.User.id == confirmation.user_id)
        .first()
    )
    if not user:
        return ConfirmationCodeOut(
            status_code=status.HTTP_404_NOT_FOUND,
            message="User not found",
        )

    user.is_verified = VerificationStatus.verified
    confirmation.status = CodeStatus.used
    db.commit()

    return ConfirmationCodeOut(
        status_code=status.HTTP_200_OK,
        message="Account verified successfully. You can now log in.",
    )
