class_name Five extends Resource

static func create(test : Signal) -> Five:
	var ret : Five = Five.new()
	
	return ret

func testPrint():
	print("FIVE")
