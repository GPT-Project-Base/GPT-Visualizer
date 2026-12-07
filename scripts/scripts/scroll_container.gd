extends ScrollContainer

@onready var scroll = $"."
@onready var vbox = $GridContainer

func _ready():
  # Fill width, but let height grow with content
  vbox.size_flags_horizontal = Control.SIZE_EXPAND_FILL
  # Do NOT set size_flags_vertical = SIZE_EXPAND_FILL
