extends CharacterBody3D
@export var speed := 4.2
@export var mouse_sensitivity := 0.002
@onready var head: Node3D = $Head
@onready var camera: Camera3D = $Head/Camera3D
var gravity := 18.0
var notebook_open := false
func _unhandled_input(event: InputEvent) -> void:
 if event is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
  rotate_y(-event.relative.x * mouse_sensitivity)
  head.rotate_x(-event.relative.y * mouse_sensitivity)
  head.rotation.x = clamp(head.rotation.x, deg_to_rad(-80), deg_to_rad(80))
 if event.is_action_pressed("ui_cancel"): Input.mouse_mode = Input.MOUSE_MODE_VISIBLE
 if event is InputEventKey and event.pressed and event.keycode == KEY_N:
  notebook_open = !notebook_open
  print("Блокнот: ", "открыт" if notebook_open else "закрыт")
 if event.is_action_pressed("interact"): _try_interact()
func _physics_process(delta: float) -> void:
 if not is_on_floor(): velocity.y -= gravity * delta
 var input_dir := Input.get_vector("move_left", "move_right", "move_forward", "move_back")
 var direction := (transform.basis * Vector3(input_dir.x, 0, input_dir.y)).normalized()
 velocity.x = direction.x * speed
 velocity.z = direction.z * speed
 move_and_slide()
func _try_interact() -> void:
 var query := PhysicsRayQueryParameters3D.create(camera.global_position, camera.global_position - camera.global_transform.basis.z * 3.0)
 var hit := get_world_3d().direct_space_state.intersect_ray(query)
 if hit and hit.collider.has_method("interact"): hit.collider.interact(self)
