import enum


class PreviewStatus(str, enum.Enum):
    is_preview = "is_preview"
    is_not_preview = "is_not_preview"
