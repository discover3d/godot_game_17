extends Node2D

@export var laser_tscn: PackedScene


func _process(_delta):
	
	
	# MOVEMENT
	
	# Gets the mouse position in the world.
	var mouse_position = get_global_mouse_position()
	# Player object will be at the mouse position on the x-axis.
	position.x = mouse_position.x


	# SHOOTING
	
	# Player klikt met de muis.
	if Input.is_action_just_pressed("fire"):
		# Create a "Laser" object.
		var new_laser = laser_tscn.instantiate()
		# Add it to the "Main" node.
		add_sibling(new_laser)
		# Set laser position to the player position
		new_laser.position = position
