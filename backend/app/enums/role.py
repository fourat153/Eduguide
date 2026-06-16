import enum


class Role(str, enum.Enum):
    admin = "admin"
    teacher = "teacher"
    student = "student"
