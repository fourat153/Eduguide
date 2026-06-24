from fastapi import status
from sqlalchemy.orm import Session

from app.models.user import User
from app.schema.user import UserOut


def get_user_by_email(email: str, db: Session) -> User | None:
    return db.query(User).filter(User.email == email).first()


def get_user(user_id: int, db: Session) -> UserOut:
    """Fetch a user by id and wrap it in the standard ``UserOut`` envelope."""
    user = db.query(User).filter(User.id == user_id).first()
    if not user:
        return UserOut(
            status_code=status.HTTP_404_NOT_FOUND,
            message="User not found",
        )
    return UserOut.model_validate(
        user,
        update={
            "status_code": status.HTTP_200_OK,
            "message": "User retrieved successfully",
        },
    )
