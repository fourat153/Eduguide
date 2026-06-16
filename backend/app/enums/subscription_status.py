import enum


class SubscriptionStatus(str, enum.Enum):
    active = "active"
    pending = "pending"
    expired = "expired"
