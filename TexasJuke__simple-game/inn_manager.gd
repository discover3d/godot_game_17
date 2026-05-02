extends Node3D

const INN_SCENE := preload("res://scenes/buildings/Inn.tscn")
const CHECK_RADIUS := 150.0

@export var gps_position: Vector3 = Vector3.ZERO

func _inn_nearby() -> bool:
    for child in get_children():
        if child is Node3D and child.global_transform.origin.distance_to(gps_position) <= CHECK_RADIUS:
            return true
    return false

func _ready() -> void:
    if not _inn_nearby():
        var inn = INN_SCENE.instantiate()
        inn.position = gps_position
        add_child(inn)
