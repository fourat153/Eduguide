"""add confirmation_codes table

Revision ID: a1b2c3d4e5f6
Revises: 9d3dcc72bdbc
Create Date: 2026-06-16 00:00:00.000000

"""
from typing import Sequence, Union

from alembic import op
import sqlalchemy as sa


# revision identifiers, used by Alembic.
revision: str = 'a1b2c3d4e5f6'
down_revision: Union[str, None] = '9d3dcc72bdbc'
branch_labels: Union[str, Sequence[str], None] = None
depends_on: Union[str, Sequence[str], None] = None


def upgrade() -> None:
    op.create_table(
        'confirmation_codes',
        sa.Column('id', sa.Integer(), nullable=False),
        sa.Column('user_id', sa.Integer(), nullable=False),
        sa.Column('email', sa.String(length=255), nullable=False),
        sa.Column('code', sa.String(length=255), nullable=False),
        sa.Column(
            'status',
            sa.Enum('pending', 'used', 'expired', name='codestatus'),
            nullable=False,
        ),
        sa.Column('expires_at', sa.DateTime(timezone=True), nullable=False),
        sa.Column(
            'created_at',
            sa.DateTime(timezone=True),
            server_default=sa.text('now()'),
            nullable=False,
        ),
        sa.ForeignKeyConstraint(['user_id'], ['users.id']),
        sa.PrimaryKeyConstraint('id'),
    )
    op.create_index(
        op.f('ix_confirmation_codes_user_id'),
        'confirmation_codes',
        ['user_id'],
        unique=False,
    )
    op.create_index(
        op.f('ix_confirmation_codes_email'),
        'confirmation_codes',
        ['email'],
        unique=False,
    )
    op.create_index(
        op.f('ix_confirmation_codes_code'),
        'confirmation_codes',
        ['code'],
        unique=True,
    )


def downgrade() -> None:
    op.drop_index(op.f('ix_confirmation_codes_code'), table_name='confirmation_codes')
    op.drop_index(op.f('ix_confirmation_codes_email'), table_name='confirmation_codes')
    op.drop_index(op.f('ix_confirmation_codes_user_id'), table_name='confirmation_codes')
    op.drop_table('confirmation_codes')
    sa.Enum(name='codestatus').drop(op.get_bind(), checkfirst=True)
