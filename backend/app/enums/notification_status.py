import enum


class NotificationStatus(str, enum.Enum):
    seen = "seen"
    not_seen = "not_seen"
