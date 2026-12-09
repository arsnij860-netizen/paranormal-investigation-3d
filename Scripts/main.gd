extends Node3D
const CASES := [
 {"name":"Дух","clues":["ЭМП 5","Радиоприёмник","Записи в блокноте"]},
 {"name":"Фантом","clues":["Ультрафиолет","Минусовая температура","Лазерная проекция"]},
 {"name":"Полтергейст","clues":["ЭМП 5","Радиоприёмник","Ультрафиолет"]},
 {"name":"Тень","clues":["Минусовая температура","Записи в блокноте","Лазерная проекция"]},
 {"name":"Демон","clues":["Ультрафиолет","ЭМП 5","Записи в блокноте"]}
]
var current_case: Dictionary
var peer := ENetMultiplayerPeer.new()
func _ready() -> void:
 randomize()
 current_case = CASES.pick_random()
 print("Случай расследования: ", current_case.name)
 Input.mouse_mode = Input.MOUSE_MODE_CAPTURED
func host_game(port: int = 2456, max_players: int = 4) -> Error:
 var err := peer.create_server(port, max_players)
 if err == OK: multiplayer.multiplayer_peer = peer
 return err
func join_game(address: String, port: int = 2456) -> Error:
 var err := peer.create_client(address, port)
 if err == OK: multiplayer.multiplayer_peer = peer
 return err
