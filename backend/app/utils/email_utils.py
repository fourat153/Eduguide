import logging
from pathlib import Path
from typing import Any

from jinja2 import Environment, FileSystemLoader, select_autoescape

from app.config import settings
from app.enums.email_template import EmailTemplate

logger = logging.getLogger("eduguide.email")

TEMPLATES_DIR = Path(__file__).parent / "templates"

_jinja_env = Environment(
    loader=FileSystemLoader(str(TEMPLATES_DIR)),
    autoescape=select_autoescape(["html", "xml"]),
)


def render_template(template: EmailTemplate, context: dict[str, Any]) -> str:
    """Render an HTML email template, injecting common app-wide values."""
    base_context = {
        "app_name": settings.app_name,
        "expire_hours": settings.confirmation_code_expire_hours,
    }
    base_context.update(context)
    tpl = _jinja_env.get_template(f"{template.value}.html")
    return tpl.render(**base_context)


async def send_email(
    subject: str,
    recipients: list[str],
    template: EmailTemplate,
    context: dict[str, Any],
) -> None:
    """Render ``template`` and email it to ``recipients``.

    When SMTP credentials are not configured (``settings.mail_enabled`` is False)
    the rendered email is logged instead of sent, so local development and tests
    never require a live mail server.
    """
    html_body = render_template(template, context)

    if not settings.mail_enabled:
        logger.info(
            "Email sending disabled — would send %r to %s\n%s",
            subject,
            recipients,
            html_body,
        )
        return

    # Imported lazily so the app boots even if fastapi-mail isn't installed
    # in environments that never send real email.
    from fastapi_mail import ConnectionConfig, FastMail, MessageSchema, MessageType

    conf = ConnectionConfig(
        MAIL_USERNAME=settings.mail_username,
        MAIL_PASSWORD=settings.mail_password,
        MAIL_FROM=settings.mail_from,
        MAIL_FROM_NAME=settings.mail_from_name,
        MAIL_PORT=settings.mail_port,
        MAIL_SERVER=settings.mail_server,
        MAIL_STARTTLS=settings.mail_starttls,
        MAIL_SSL_TLS=settings.mail_ssl_tls,
        USE_CREDENTIALS=True,
        VALIDATE_CERTS=True,
    )
    message = MessageSchema(
        subject=subject,
        recipients=recipients,
        body=html_body,
        subtype=MessageType.html,
    )
    await FastMail(conf).send_message(message)
