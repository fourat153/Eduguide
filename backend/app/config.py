from functools import lru_cache

from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    """Application settings loaded from environment variables / .env file."""

    app_name: str = "Eduguide"
    environment: str = "development"
    debug: bool = True

    database_url: str

    cors_origins: str = "http://localhost:3000"

    # URL of the frontend, used to build links inside transactional emails.
    frontend_url: str = "http://localhost:3000"

    # JWT / authentication
    secret_key: str = "change-me-in-production"
    algorithm: str = "HS256"
    access_token_expire_minutes: int = 60 * 24  # 1 day

    # How long (in hours) an email confirmation code stays valid.
    confirmation_code_expire_hours: int = 24

    # Email / SMTP. When mail_username is empty the email util becomes a no-op
    # (it logs the message instead of sending it) so local dev never crashes.
    mail_username: str = ""
    mail_password: str = ""
    mail_from: str = "no-reply@eduguide.app"
    mail_from_name: str = "Eduguide"
    mail_server: str = "smtp.gmail.com"
    mail_port: int = 587
    mail_starttls: bool = True
    mail_ssl_tls: bool = False

    model_config = SettingsConfigDict(
        env_file=".env",
        env_file_encoding="utf-8",
        case_sensitive=False,
        extra="ignore",
    )

    @property
    def cors_origins_list(self) -> list[str]:
        return [origin.strip() for origin in self.cors_origins.split(",") if origin.strip()]

    @property
    def mail_enabled(self) -> bool:
        return bool(self.mail_username and self.mail_password)


@lru_cache
def get_settings() -> Settings:
    return Settings()


settings = get_settings()
