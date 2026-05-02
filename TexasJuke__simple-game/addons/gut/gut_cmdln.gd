extends SceneTree

func _initialize():
    var all_passed := true

    var test_scene = load("res://test/inn_manager_test.gd").new()
    get_root().add_child(test_scene)
    var ok = test_scene.run()
    if ok:
        print("InnManager test PASS")
    else:
        print("InnManager test FAIL")
        all_passed = false
    test_scene.queue_free()

    test_scene = load("res://test/spawner_test.gd").new()
    get_root().add_child(test_scene)
    ok = test_scene.run()
    if ok:
        print("Spawner test PASS")
    else:
        print("Spawner test FAIL")
        all_passed = false

    if all_passed:
        quit(0)
    else:
        quit(1)
