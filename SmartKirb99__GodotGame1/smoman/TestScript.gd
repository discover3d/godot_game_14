extends CharacterBody3D

@export var speed = 14 #Fast

var bruv = Vector3.ZERO #0,0,0 X/Length, Y/Height, Z/Width

func _physics_process(delta): #Delta prevents lag spikes, and _physics_process processes physics
	var lookingAround = Vector3.ZERO
	if Input.is_physical_key_pressed(KEY_RIGHT): #Right Key Press to look right
		#Who goes there
