class_name MessageBoard extends Control

const MESSAGES_SENT_LABEL_STRING: String = "Messages Sent By You: "

@export var message_board_message_packed_scene: PackedScene
@onready var messages_container: VBoxContainer = %MessagesContainer
@onready var message_content_field: TextEdit = %MessageContentField
@onready var scroll_container: ScrollContainer = %ScrollContainer
@onready var messages_sent_label: Label = %MessagesSentLabel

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
	
	for message: Dictionary in message_history:
		post_message(message.authorName, message.message)

func set_messages_sent_count(count: int) -> void:
	messages_sent_label.text = MESSAGES_SENT_LABEL_STRING + str(count)

func _on_send_button_pressed():
	var message_content: String = message_content_field.text
	message_sent.emit(message_content)
	#.set_deferred.call_deferred lmao
	scroll_container.get_v_scroll_bar().set_deferred.call_deferred("value", scroll_container.get_v_scroll_bar().max_value)

func _on_leave_button_pressed():
	leave_pressed.emit()
