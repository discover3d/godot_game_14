class_name Four extends Resource

func create(test : Signal) -> Four:
	var ret : Four = Four.new()
	
	test.connect(ret.testPrint)
	
	return ret

func testPrint():
	print("FOUR")
