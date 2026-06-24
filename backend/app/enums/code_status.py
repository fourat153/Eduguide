import enum


class CodeStatus(str, enum.Enum):
    pending = "pending"
    used = "used"
    expired = "expired"
