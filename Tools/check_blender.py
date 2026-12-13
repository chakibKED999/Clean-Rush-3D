"""blender -b --factory-startup --python-exit-code 1 -P Tools/check_blender.py"""
import bpy,gzip,tempfile,sys,hashlib
from pathlib import Path
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'Art'))
import meshkit
def digest(p):
    with gzip.open(p) as f:return hashlib.sha256(f.read()).hexdigest()
with tempfile.TemporaryDirectory() as folder:
    source=meshkit.RES
    meshkit.RES=Path(folder)
    for file in sorted((root/'Art').glob('*.blend')):
        bpy.ops.wm.open_mainfile(filepath=str(file),load_ui=False,use_scripts=False)
        name=bpy.context.scene['rush_pack']
        assert name==file.stem
        meshkit.export()
        pack=name+'.bytes'
        assert digest(source/pack)==digest(meshkit.RES/pack),pack+' differs from the Blender source'
        print('MATCH',file.name)

