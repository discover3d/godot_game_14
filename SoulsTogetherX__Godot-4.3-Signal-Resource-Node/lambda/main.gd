extends Node2D

signal test

func _ready() -> void:
	One.create(test)
	Two.create(test)
	Three.create(test)
	
	var four = Four.new()
	four.create(test)
	
	var five = Five.create(test)
	test.connect(five.testPrint)
	
	test.emit()
