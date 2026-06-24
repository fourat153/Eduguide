import enum


class EmailTemplate(str, enum.Enum):
    """Maps to an HTML file in ``app/utils/templates`` (without the extension)."""

    confirm_account = "confirm_account"
