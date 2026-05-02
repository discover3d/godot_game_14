extends CharacterBody2D

@onready var animation: AnimationPlayer = get_node("AnimationPlayer")
@onready var texture: Sprite2D = get_node("Texture")
@export var move_speed: float = 256.0

var can_attack: bool = true

func _physics_process(_delta: float) -> void:
	if can_attack == false:
		return
	move()
	animate()
	attack_handler()

func move() -> void:
	var direction: Vector2 = get_direction()
	velocity = direction * move_speed
	move_and_slide()
	

func get_direction() -> Vector2:
	return Vector2(
		Input.get_axis("left", "right"),
		Input.get_axis("up", "down")
	).normalized()

func animate() -> void:
	if velocity == Vector2.ZERO:
		animation.stop()
	if velocity.x > 0:
		texture.flip_h = false
		animation.play("walking_side")
	if velocity.x < 0:
		texture.flip_h = true
		animation.play("walking_side")
	if velocity.y < 0:
		animation.play("walking_up")
	if velocity.y > 0:
		animation.play("walking_down")

func attack_handler() -> void:
	if Input.is_action_just_pressed("attack") and can_attack:
		can_attack = false
		if velocity.y > 0:
			animation.play("attack_down")
		if velocity.y < 0:
			animation.play("attack_up")
		if velocity.x > 0 or velocity.x < 0:
			animation.play("attack_side")

func _on_animation_finished(_anim_name: String) -> void:
	can_attack = true
