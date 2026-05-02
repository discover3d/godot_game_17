extends Node

func run() -> bool:
    var spawner = load("res://Spawner.gd").new()
    add_child(spawner)
    spawner.spawn_tree(Vector3.ZERO)
    if spawner.get_child_count() == 0:
        return false
    var child = spawner.get_child(0)
    return child.get_script().resource_path == "res://scenes/resources/Tree.gd"
