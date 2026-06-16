import enum


class BookEnrollmentStatus(str, enum.Enum):
    pending = "pending"
    accepted = "accepted"
    refused = "refused"
