extends CharacterBody3D

# How fast the player moves in meters per second.
# The downward acceleration when in the air, in meters per second squared.
@export var fall_acceleration = 75 #Here's Gravity

var target_velocity = Vector3.ZERO #What's Vector3.ZERO???


func _physics_process(delta): # A Function callled _physics_process with the input of delta
	
	# Vertical Velocity
	if not is_on_floor(): # If in the air, fall towards the floor. Literally gravity
		target_velocity.y = target_velocity.y - (fall_acceleration * delta) #Gravities the Bean

	# Moving the Character
	velocity = target_velocity #Sets the velocity to the target velocity
	move_and_slide() #Checks collisions
