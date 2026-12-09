extends CharacterBody3D
@export var patrol_speed := 1.5
@export var chase_speed := 3.2
@export var detection_distance := 10.0
@export var catch_distance := 1.4
var player: Node3D
var patrol_points: Array[Vector3] = []
var patrol_index := 0
var gravity := 18.0
func _ready() -> void:
 player = get_parent().get_node_or_null("Player")
 var origin := global_position
 patrol_points = [origin + Vector3(5,0,0), origin + Vector3(5,0,5), origin + Vector3(-5,0,5), origin + Vector3(-5,0,0)]
func _physics_process(delta: float) -> void:
 if player == null: return
 var distance := global_position.distance_to(player.global_position)
 var chasing := distance < detection_distance
 var target: Vector3 = player.global_position if chasing else patrol_points[patrol_index]
 if not chasing and global_position.distance_to(target) < 0.6:
  patrol_index = (patrol_index + 1) % patrol_points.size()
  target = patrol_points[patrol_index]
 var flat_target := Vector3(target.x, global_position.y, target.z)
 var dir := global_position.direction_to(flat_target)
 velocity.x = dir.x * (chase_speed if chasing else patrol_speed)
 velocity.z = dir.z * (chase_speed if chasing else patrol_speed)
 if not is_on_floor(): velocity.y -= gravity * delta
 move_and_slide()
 if distance < catch_distance: print("Призрак поймал игрока — расследование окончено")
