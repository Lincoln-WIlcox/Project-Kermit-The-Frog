extends Node

const SERVER_URL = "ws://localhost:5144/chat"

@onready var hub: HubConnection
@onready var message_board: MessageBoard = $MessageBoard
@onready var room_list: RoomList = $RoomList

func _ready():
	hub = HubConnection.new()
	add_child(hub)
	hub.on("ReceiveMessage", func(message_name: String, message_content: String): message_board.post_message(message_name, message_content))
	hub.on("AddRoomListing", func(room_name: String): room_list.add_room_listing(room_name))
	hub.on("RemoveRoomListing", func(room_name: String): room_list.remove_room_listing(room_name))
	hub.on("SetRoomList", func(room_names: Array): room_list.set_room_list(room_names))
	hub.on("SetMessageHistory", func(message_history: Array): message_board.set_board(message_history))
	hub.on("SetMessagesSentCount", func(messages_count: int): message_board.set_messages_sent_count(messages_count))
	
	hub.connect_to_url(SERVER_URL)
	await hub.connected
	print("connected!")

func _go_to_message_board() -> void:
	room_list.hide()
	message_board.show()

func _go_to_room_list() -> void:
	message_board.hide()
	room_list.show()

func _on_message_board_message_sent(message_content):
	hub.invoke("SendMessage", [message_content])

func _on_message_board_leave_pressed():
	hub.invoke("DisconnectPlayer")
	_go_to_room_list()

func _on_room_list_room_listing_posted(room_name: String):
	hub.invoke("AddRoom", [room_name])

func _on_room_list_join_pressed(room_name: String, player_name: String):
	hub.invoke("ConnectPlayer", [room_name, player_name])
	_go_to_message_board()
 
