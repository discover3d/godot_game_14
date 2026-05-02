#	Every godot script file is its own class!!!


#	A class that is responsible for the player movement.
#
#	Calling move_and_slide() in a frame updates the velocity of the CharacterBody3D.
#	Most of the logic plays around modifying the velocity value and call move_and_slide() at the end.
#	The CharacterBody3D object does not keep itself upright.
#	To prevent it to weirdly turn around when interacting with weird edges, rotation is set manually,
#	while everything movement related is done through setting the velocity manually.
class_name Player extends CharacterBody3D


#	Keep track of the mouse position of the current frame
#	and the mouse movement of the last frame.
#	The mouse position is the pixel value on the screen. See Docs.
var MOUSE_POS_CURRENT: Vector2 = Vector2(0,0)
var MOUSE_POS_PAST: Vector2 = Vector2(0,0)

var MOUSE_SENSITIVITY: float = 0.1
var VIEWPORT_SIZE = null
var WRAP_MARGIN = 0

const GRAVITY = 9.81
const DAMP_CONST = 100
const JUMP_BOOST = 5
var VELOCITY_MULTIPLIER: float = 5.0 

enum VIEW_MODE {FREE, BIRD, GROUND, TOP}
var VIEW: VIEW_MODE = VIEW_MODE.FREE

"""
	Handles input logic for free view movement.
	Free View is like noclip in Source engine games.
	
	Args:
		delta - delta time
"""
func _free_view_movement(delta: float) -> void:
	
	Input.mouse_mode = Input.MOUSE_MODE_CONFINED_HIDDEN
	
	#	Speed modifier
	if Input.is_action_pressed("camera_fast"):
		VELOCITY_MULTIPLIER = 20.0
	if Input.is_action_pressed("camera_slow"):
		VELOCITY_MULTIPLIER = 1.0
		
	#	Camera movement on y-axis
	if Input.is_action_pressed("camera_rotate_right"):
		rotation.y -= 0.025
	if Input.is_action_pressed("camera_rotate_left"):
		rotation.y += 0.025
		
	#	Camera movement on z-axis
	if Input.is_action_pressed("camera_rotate_down"):
		rotation.z -= 0.025
	if Input.is_action_pressed("camera_rotate_up"):
		rotation.z += 0.025
		
	#	Drag your viewport with right-click.	
	if Input.is_action_just_pressed("camera_freeview"):
		Input.mouse_mode = Input.MOUSE_MODE_CAPTURED
	if Input.is_action_pressed("camera_freeview"):
		rotation.y += (MOUSE_POS_PAST[0] - MOUSE_POS_CURRENT[0]) * MOUSE_SENSITIVITY 
		rotation.z += (MOUSE_POS_PAST[1] - MOUSE_POS_CURRENT[1]) * MOUSE_SENSITIVITY
	if Input.is_action_just_released("camera_freeview"):
		Input.mouse_mode = Input.MOUSE_MODE_CONFINED_HIDDEN
		
	#	WASD Movement logic
	if Input.is_action_pressed("camera_forwards"):
		velocity = (global_transform.basis.x * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_backwards"):
		velocity = (-global_transform.basis.x * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_right"):
		velocity = (global_transform.basis.z * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_left"):
		velocity = (-global_transform.basis.z * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_ascend"):
		velocity = (global_transform.basis.y * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_descend"):
		velocity = (-global_transform.basis.y * VELOCITY_MULTIPLIER)
		
	# Prevent player rotating the camera too far and making front-flips
	if rotation.z > PI/2:
		rotation.z = PI/2-0.01
	if rotation.z < (-PI/2):
		rotation.z = (-PI/2)+0.01
		
	velocity *= (DAMP_CONST * delta)
	
	VELOCITY_MULTIPLIER = 5.0

"""
	Handles input and movement logic for bird view.
	Similar to Cities Skylines camera movement.
	
	Args:
		delta - delta time.
"""
func _bird_view_movement(delta: float) -> void:
	
	Input.mouse_mode = Input.MOUSE_MODE_CONFINED_HIDDEN
	
	#	Speed modifier
	if Input.is_action_pressed("camera_fast"):
		VELOCITY_MULTIPLIER = 20.0
	if Input.is_action_pressed("camera_slow"):
		VELOCITY_MULTIPLIER = 1.0
	
	#	Camera movement on y-axis and z-axis
	if Input.is_action_pressed("camera_rotate_right"):
		rotation.y -= 0.025
	if Input.is_action_pressed("camera_rotate_left"):
		rotation.y += 0.025
	if Input.is_action_pressed("camera_rotate_down"):
		rotation.z -= 0.025
	if Input.is_action_pressed("camera_rotate_up"):
		rotation.z += 0.025
		
	#	Looking around logic (I still cant find it)
	rotation.y += (MOUSE_POS_PAST[0] - MOUSE_POS_CURRENT[0]) * MOUSE_SENSITIVITY 
	rotation.z += (MOUSE_POS_PAST[1] - MOUSE_POS_CURRENT[1]) * MOUSE_SENSITIVITY
		
	# Prevent player rotating the camera too far and making front-flips.
	# Also, in bird view, player shouldnt be able to look in the sky.
	# This is social commentary.
	
	if rotation.z > 0:
		rotation.z = -0.01
	if rotation.z < (-PI/2):
		rotation.z = (-PI/2)+0.01
	
	# Allow movement while rotating.
	# Not proud of this solution
	var rotation_z_old: float = rotation.z
	rotation.z = 0
	
	#	WASD Movement logic
	if Input.is_action_pressed("camera_forwards"):
		velocity += (global_transform.basis.x * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_backwards"):
		velocity += (-global_transform.basis.x * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_right"):
		velocity += (global_transform.basis.z * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_left"):
		velocity += (-global_transform.basis.z * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_ascend"):
		velocity += (global_transform.basis.y * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_descend"):
		velocity += (-global_transform.basis.y * VELOCITY_MULTIPLIER)
		
	rotation.z = rotation_z_old
	
	velocity *= (DAMP_CONST * delta)
	
	VELOCITY_MULTIPLIER = 5.0

"""
	Handles input and movement logic for the ground view.
	Similar to a FPS view.
	
	Args:
		delta - Delta time
"""
func _ground_view_movement(delta: float) -> void:
	
	Input.mouse_mode = Input.MOUSE_MODE_CONFINED_HIDDEN
	
	#	Speed modifier
	if Input.is_action_pressed("camera_fast"):
		VELOCITY_MULTIPLIER = 20.0
	if Input.is_action_pressed("camera_slow"):
		VELOCITY_MULTIPLIER = 1.0
		
	#	Movement Y-Axis/Z-Axis Logic
	if Input.is_action_pressed("camera_rotate_right"):
		rotation.y -= 0.025
	if Input.is_action_pressed("camera_rotate_left"):
		rotation.y += 0.025
	if Input.is_action_pressed("camera_rotate_down"):
		rotation.z -= 0.025
	if Input.is_action_pressed("camera_rotate_up"):
		rotation.z += 0.025
		
	#	Looking around logic
	rotation.y += (MOUSE_POS_PAST[0] - MOUSE_POS_CURRENT[0]) * MOUSE_SENSITIVITY 
	rotation.z += (MOUSE_POS_PAST[1] - MOUSE_POS_CURRENT[1]) * MOUSE_SENSITIVITY
		
	#	Setting boundaries on viewport movement
	if rotation.z > PI/2:
		rotation.z = PI/2-0.01
	if rotation.z < (-PI/2):
		rotation.z = (-PI/2)+0.01
	
	#	Allows turning while walking
	var rotation_z_old: float = rotation.z
	rotation.z = 0
	
	if Input.is_action_pressed("camera_forwards"):
		velocity += (global_transform.basis.x * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_backwards"):
		velocity += (-global_transform.basis.x * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_right"):
		velocity += (global_transform.basis.z * VELOCITY_MULTIPLIER)
	if Input.is_action_pressed("camera_left"):
		velocity += (-global_transform.basis.z * VELOCITY_MULTIPLIER)
		
	if Input.is_action_just_pressed("camera_jump") and is_on_floor():
		velocity.y += JUMP_BOOST
		
	rotation.z = rotation_z_old
	
	#	Damp only x-z motion, the rest is gravity
	velocity.x *= (DAMP_CONST * delta)
	velocity.z *= (DAMP_CONST * delta)
	velocity.y -= GRAVITY * delta
	
	VELOCITY_MULTIPLIER = 5.0

"""
	Wraps the mouse from one side to the other horizontally.
"""
func _mouse_wrap():
	
	if MOUSE_POS_CURRENT.x <= WRAP_MARGIN:
		Input.warp_mouse(Vector2(VIEWPORT_SIZE.x - (WRAP_MARGIN+1), MOUSE_POS_CURRENT.y))
		MOUSE_POS_PAST = Vector2(VIEWPORT_SIZE.x - (WRAP_MARGIN+1), MOUSE_POS_PAST.y)
	elif MOUSE_POS_CURRENT.x >= VIEWPORT_SIZE.x - WRAP_MARGIN:
		Input.warp_mouse(Vector2((WRAP_MARGIN+1), MOUSE_POS_CURRENT.y))
		MOUSE_POS_PAST = Vector2((WRAP_MARGIN+1), MOUSE_POS_PAST.y)

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	VIEWPORT_SIZE = get_viewport().size
	# Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	
	MOUSE_POS_CURRENT = get_viewport().get_mouse_position()
	_mouse_wrap()
	MOUSE_POS_CURRENT *= MOUSE_SENSITIVITY
	
	if Input.is_action_just_released("camera_switch"):
		VIEW = (VIEW + 1) % VIEW_MODE.size()
		match VIEW:
			VIEW_MODE.GROUND:
				motion_mode = MOTION_MODE_GROUNDED
			_:
				motion_mode = MOTION_MODE_FLOATING

	match VIEW:
		VIEW_MODE.FREE:
			_free_view_movement(delta)
		VIEW_MODE.BIRD:
			_bird_view_movement(delta)
		VIEW_MODE.GROUND:
			_ground_view_movement(delta)
		VIEW_MODE.TOP:
			pass
	
	#	Saves the current position of the mouse.
	MOUSE_POS_PAST = MOUSE_POS_CURRENT
	
	#	This is responsible for actually giving the Character movement.
	move_and_slide()
