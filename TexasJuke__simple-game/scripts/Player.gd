extends Node3D

@onready var map_root: Node3D = $MapRoot

func _on_position_updated(new_position: Vector3) -> void:
    if map_root:
        map_root.global_position = new_position
