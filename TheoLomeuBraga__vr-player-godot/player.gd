extends XROrigin3D


var interface : XRInterface





func _ready() -> void:
	interface = XRServer.find_interface("OpenXR")
	if interface and interface.is_initialized():
		get_viewport().use_xr = true
		pass




func _process(delta) -> void:
	pass
	
