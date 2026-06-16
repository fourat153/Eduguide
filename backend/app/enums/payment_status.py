import enum


class PaymentStatus(str, enum.Enum):
    pending = "pending"
    accepted = "accepted"
    refused = "refused"
