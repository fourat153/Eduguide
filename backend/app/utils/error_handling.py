from sqlalchemy.exc import IntegrityError, SQLAlchemyError
from sqlalchemy.orm import Session


def exception_handler(error: Exception, db: Session | None = None) -> str:
    """Translate an exception into a safe, human-readable message.

    The session is rolled back by the caller; it is accepted here only to keep a
    uniform signature across routers.
    """
    if isinstance(error, IntegrityError):
        detail = str(getattr(error, "orig", error)).lower()
        if "unique" in detail or "duplicate" in detail:
            return "A record with these details already exists."
        return "The operation violates a database constraint."
    if isinstance(error, SQLAlchemyError):
        return "A database error occurred. Please try again."
    return str(error) or "An unexpected error occurred."
