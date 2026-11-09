class_name RoomListing extends HBoxContainer

signal join_pressed

@onready var _room_name_label: Label = $RoomName

func _on_button_pressed():
	join_pressed.emit()

func use_room_name(new_room_name: String) -> void:
	_room_name_label.text = new_room_name

func get_room_name() -> String:
	return _room_name_label.text
