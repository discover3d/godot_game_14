class_name One extends Node

static func create(test : Signal) -> One:
	var ret : One = One.new()
	
	test.connect(ret.testPrint)
	
	return ret

func testPrint():
	print("ONE")
