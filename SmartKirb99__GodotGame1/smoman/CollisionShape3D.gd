extends Node3D

var collision_shape: CollisionShape3D
var mesh_instance: MeshInstance3D

func _ready():
	collision_shape = $StaticBody3D/CollisionShape3D
	mesh_instance = $StaticBody3D/CollisionShape3D
	
	if (collision_shape and mesh_instance):
		
		_rescale_mesh()
		
func _on_transform_changed():
	_rescale_mesh()
	
func _rescale_mesh():
	var scale = collision_shape.scale
	mesh_instance.scale = scale
			
		
