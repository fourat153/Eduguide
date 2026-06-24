import uuid
from datetime import datetime, timedelta, timezone

from fastapi import APIRouter, Depends, status
from sqlalchemy.orm import Session

from app import models
from app.config import settings
from app.database import get_db
from app.enums.code_status import CodeStatus
from app.enums.email_template import EmailTemplate
from app.schema.confirmation_code import ConfirmationCodeCreate
from app.schema.user import UserCreate, UserOut
from app.services.user import get_user
from app.utils import oauth2
from app.utils.email_utils import send_email
from app.utils.error_handling import exception_handler
from app.utils.security import hash_password

router = APIRouter(prefix="/users", tags=["users"])


def add_confirmation_code(
    confirmation_code: ConfirmationCodeCreate, db: Session
) -> models.ConfirmationCode:
    record = models.ConfirmationCode(**confirmation_code.model_dump())
    db.add(record)
    db.flush()
    return record


async def send_confirmation_mail(user: models.User, db: Session) -> None:
    code = str(uuid.uuid4())
    confirmation_code = ConfirmationCodeCreate(
        user_id=user.id,
        email=user.email,
        code=code,
        status=CodeStatus.pending,
        expires_at=datetime.now(timezone.utc)
        + timedelta(hours=settings.confirmation_code_expire_hours),
    )
    add_confirmation_code(confirmation_code, db)

    confirmation_url = f"{settings.frontend_url}/verify-account?code={code}"
    await send_email(
        subject="Account Confirmation",
        recipients=[user.email],
        template=EmailTemplate.confirm_account,
        context={
            "first_name": user.first_name,
            "role": user.role.value,
            "confirmation_url": confirmation_url,
        },
    )


@router.post("", response_model=UserOut, status_code=status.HTTP_201_CREATED)
async def create_user(entry: UserCreate, db: Session = Depends(get_db)):
    existing = db.query(models.User).filter(models.User.email == entry.email).first()
    if existing:
        return UserOut(
            status_code=status.HTTP_400_BAD_REQUEST,
            message="User with this email already exists",
        )

    if entry.password != entry.confirm_password:
        return UserOut(
            status_code=status.HTTP_400_BAD_REQUEST,
            message="Passwords must match!",
        )

    try:
        data = entry.model_dump(exclude={"confirm_password"})
        data["hashed_password"] = hash_password(data.pop("password"))
        user = models.User(**data)
        db.add(user)
        db.flush()
        await send_confirmation_mail(user, db)
        db.commit()
        db.refresh(user)
    except Exception as exc:
        db.rollback()
        error = exception_handler(exc, db)
        return UserOut(
            status_code=status.HTTP_400_BAD_REQUEST,
            message=error,
        )

    return UserOut.model_validate(
        user,
        
            "status_code": status.HTTP_201_CREATED,
            "message": "User created successfully and a confirmation email sent.",
        
    )


@router.get("/me", response_model=UserOut, status_code=status.HTTP_200_OK)
def get_current(
    db: Session = Depends(get_db),
    current_user=Depends(oauth2.get_current_user),
):
    return get_user(current_user.user_id, db)


@router.get("/{user_id}", response_model=UserOut, status_code=status.HTTP_200_OK)
def get_user_by_id(
    user_id: int,
    db: Session = Depends(get_db),
    current_user=Depends(oauth2.get_current_user),
):
    return get_user(user_id, db)
