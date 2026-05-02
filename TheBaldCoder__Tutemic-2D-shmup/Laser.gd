extends Node2D

@export var bullet_speed: float = 400


func _process(delta):
	
	
	# MOVEMENT
	
	# Laser moves upwards.
	position.y -= bullet_speed * delta
