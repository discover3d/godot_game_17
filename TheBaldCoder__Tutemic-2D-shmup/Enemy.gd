extends Node2D

@export var move_speed: float = 200


func _process(delta):
	
	
	# MOVEMENT
	
	# Enemy moves downwards.
	position.y += move_speed * delta
