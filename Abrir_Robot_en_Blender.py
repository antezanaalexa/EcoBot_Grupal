# En Blender: Scripting > Open > este archivo > Run Script.
# No requiere complementos ni servicios de IA.
import bpy
from pathlib import Path
base = Path(__file__).resolve().parent
modelo = base / "Assets" / "Art" / "EcoBotRojo" / "EcoBotRojo.obj"
bpy.ops.wm.obj_import(filepath=str(modelo))
for objeto in bpy.context.selected_objects:
    if objeto.type == "MESH":
        for cara in objeto.data.polygons:
            cara.use_smooth = True
bpy.ops.wm.save_as_mainfile(filepath=str(base / "EcoBotRojo.blend"))
print("Robot importado. Archivo EcoBotRojo.blend guardado.")
