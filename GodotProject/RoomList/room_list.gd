class_name RoomList extends Control

@export var room_listing_packed_scene: PackedScene
@onready var rooms = %Rooms
@onready var create_room_name: TextEdit = %CreateRoomName
@onready var player_name_edit: TextEdit = %PlayerNameEdit

signal room_listing_posted(room_name: String)
signal join_pressed(room_name: String, player_name: String)

func add_room_listing(room_name: String) -> void:
	var room_listing: RoomListing = room_listing_packed_scene.instantiate()
	rooms.add_child(room_listing)
	room_listing.use_room_name.call_deferred(room_name)
	room_listing.join_pressed.connect(_on_join_pressed.bind(room_name))

func remove_room_listing(room_name: String) -> void:
	for child: Node in rooms.get_children():
		if child is RoomListing and child.get_room_name() == room_name:
			child.queue_free()
			break

func clear_room_list() -> void:
	for child in rooms.get_children():
		child.queue_free()

func set_room_list(room_names: Array) -> void:
	clear_room_list()
	for room_name: String in room_names:
		add_room_listing(room_name)

func _on_create_room_button_pressed():
	if _is_room_name_valid():
		room_listing_posted.emit(create_room_name.text.strip_edges())

func _on_join_pressed(room_name: String):
	if _is_player_name_valid():
		join_pressed.emit(room_name, player_name_edit.text.strip_edges())

func _is_player_name_valid() -> bool:
	return player_name_edit.text.strip_edges() != ""

func _is_room_name_valid() -> bool:
	return create_room_name.text.strip_edges() != ""
