import enum


class TaskStatus(str, enum.Enum):
    pending = "pending"
    corrected = "corrected"
