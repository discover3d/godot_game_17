extends CharacterBody2D


const SPEED = 130.0
const ACCELERATION = 600
const FRICTION = 800
const JUMP_VELOCITY = -300.0


var gravity = ProjectSettings.get_setting("physics/2d/default_gravity")

@onready var animated_sprite_2d = $AnimatedSprite2D


func _physics_process(delta):
	applyGravity(delta)
	handleJump()
	var input_dir = Input.get_axis("left", "right")
	handleAcceleration(input_dir, delta)
	applyFriction(input_dir, delta)
	move_and_slide()
	updateAnimations(input_dir)

func applyGravity(delta):
	if not is_on_floor():
		velocity.y += gravity * delta

func handleJump():
	if is_on_floor():
		if Input.is_action_just_pressed("jump"):
			velocity.y = JUMP_VELOCITY
	else:
		if Input.is_action_just_released("jump") and velocity.y < 0:
			velocity.y = JUMP_VELOCITY / 2

func applyFriction(input_dir, delta):
	if input_dir == 0:
		velocity.x = move_toward(velocity.x, 0, FRICTION * delta)

func handleAcceleration(input_dir, delta):
	if input_dir != 0:
		velocity.x = move_toward(velocity.x, SPEED * input_dir, ACCELERATION * delta)

func updateAnimations(input_dir):
	if input_dir != 0:
		animated_sprite_2d.flip_h = (input_dir < 0)
		animated_sprite_2d.play("walk")
	else:
		animated_sprite_2d.play("idle")
		
	if not is_on_floor():
		animated_sprite_2d.play("jump")
