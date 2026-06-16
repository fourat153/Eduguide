import enum


class VerificationStatus(str, enum.Enum):
    verified = "verified"
    not_verified = "not_verified"
