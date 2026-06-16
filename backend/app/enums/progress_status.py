import enum


class ProgressStatus(str, enum.Enum):
    in_progress = "in_progress"
    done = "done"
    not_started = "not_started"
