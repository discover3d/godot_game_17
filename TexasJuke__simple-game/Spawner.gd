extends Node3D

const TREE_SCENE := preload("res://scenes/resources/Tree.tscn")

func spawn_tree(position: Vector3) -> void:
    var tree = TREE_SCENE.instantiate()
    tree.position = position
    add_child(tree)
