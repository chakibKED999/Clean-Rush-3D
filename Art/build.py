"""blender -b --factory-startup --python-exit-code 1 -P Art/build.py [-- cast|0|1|2|3|4|5|export]"""
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
mode=sys.argv[sys.argv.index('--')+1] if '--' in sys.argv else 'all'
if mode=='export':
    import meshkit
    meshkit.export()
else:
    if mode in ('cast','all'):import cast
    if mode!='cast':
        import islands
        for i in range(6):
            if mode in ('all',str(i)):islands.make(i)

