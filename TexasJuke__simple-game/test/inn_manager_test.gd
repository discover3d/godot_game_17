extends Node

func run() -> bool:
    var manager = load("res://inn_manager.gd").new()
    add_child(manager)
    manager.gps_position = Vector3.ZERO
    manager._ready()
    return manager.get_child_count() > 0
