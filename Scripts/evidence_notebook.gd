extends Node
class_name EvidenceNotebook
signal evidence_changed(marked: Array[String])
const ALL_EVIDENCE: Array[String] = ["ЭМП 5","Минусовая температура","Ультрафиолет","Призрачные орбы","Радиоприёмник","Записи в блокноте","Лазерная проекция"]
var marked: Array[String] = []
func toggle_evidence(clue: String) -> void:
 if not ALL_EVIDENCE.has(clue): return
 if marked.has(clue): marked.erase(clue)
 else: marked.append(clue)
 evidence_changed.emit(marked.duplicate())
func clear() -> void:
 marked.clear()
 evidence_changed.emit(marked.duplicate())
