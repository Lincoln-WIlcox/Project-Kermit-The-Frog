class_name MessageBoard extends Control

@export var message_board_message_packed_scene: PackedScene
@onready var messages_container: VBoxContainer = %MessagesContainer
@onready var message_content_field: TextEdit = %MessageContentField
@onready var scroll_container: ScrollContainer = %ScrollContainer

signal message_sent(message_content: String)
signal leave_pressed()

func post_message(message_name: String, message_content: String) -> void:
	var message_board_message: MessageBoardMessage = message_board_message_packed_scene.instantiate()
	messages_container.add_child(message_board_message)
	message_board_message.set_labels.call_deferred(message_name, message_content)

func clear_board() -> void:
	for child in messages_container.get_children():
		child.queue_free()

#message_history: Array[Array[author, message]]
func set_board(message_history: Array) -> void:
	clear_board()
	
	for message: Array in message_history:
		post_message(message[0], message[1])

func _on_send_button_pressed():
	var message_content: String = message_content_field.text
	message_sent.emit(message_content)
	#.set_deferred.call_deferred lmao
	scroll_container.get_v_scroll_bar().set_deferred.call_deferred("value", scroll_container.get_v_scroll_bar().max_value)

func _on_leave_button_pressed():
	leave_pressed.emit()
