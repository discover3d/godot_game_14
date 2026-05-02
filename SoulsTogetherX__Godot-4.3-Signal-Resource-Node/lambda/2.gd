class_name Two extends Resource

static func create(test : Signal) -> Two:
	var ret : Two = Two.new()
	
	test.connect(ret.testPrint)
	
	return ret

func testPrint():
	print("TWO")
