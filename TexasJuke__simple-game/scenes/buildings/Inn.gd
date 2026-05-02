extends Node3D

@export var owner_google_id: String = ""
@export var timestamp: int = 0

func _ready() -> void:
    add_to_group("inn")
    var walls = $Walls
    var box = BoxMesh.new()
    box.size = Vector3(4, 6, 4)
    walls.mesh = box
    var roof = $Roof
    var roof_mesh = BoxMesh.new()
    roof_mesh.size = Vector3(4, 2, 4)
    roof.mesh = roof_mesh
    roof.position.y = 3
