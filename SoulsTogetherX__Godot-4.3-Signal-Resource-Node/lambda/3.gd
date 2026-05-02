class_name Three extends Resource

static func create(test : Signal) -> Three:
	var ret : Three = Three.new()
	
	test.connect(func(): ret.testPrint())
	
	return ret

func testPrint():
	print("THREE")
