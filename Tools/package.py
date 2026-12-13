"""Package just the new project and prepared Windows build. Run after tests from this directory or the project root."""
import hashlib
from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
root=Path(__file__).resolve().parents[1]
out=root/'Builds'
out.mkdir(exist_ok=True)
def package(path,files):
    entries={}
    with ZipFile(path,'w',ZIP_DEFLATED,compresslevel=6) as z:
        for source,name in sorted(files):
            if not source.is_file() or source.suffix in ('.blend1','.pyc') or '__pycache__' in source.parts:continue
            assert not name.startswith('/') and '..' not in Path(name).parts and name not in entries
            z.write(source,name)
            entries[name]=hashlib.sha256(source.read_bytes()).digest()
    with ZipFile(path) as z:
        assert not z.testzip() and len(z.namelist())==len(entries)
        for name,d in entries.items():assert hashlib.sha256(z.read(name)).digest()==d
    print(path.name,len(entries),'verified files,',path.stat().st_size,'bytes')
files=[root/k for k in ('README.md','.gitignore','.gitattributes')]
for folder in ('Art','Assets','Packages','Player','ProjectSettings','Tests','Tools'):
    files.extend((root/folder).rglob('*'))
package(out/'CleanRush-Unity-Blender.zip',[(p,'CleanRush/'+p.relative_to(root).as_posix()) for p in files])
win=out/'UnityWindows'
if (win/'CleanRush.exe').is_file():
    files=[(p,'CleanRush/'+p.relative_to(win).as_posix()) for p in win.rglob('*') if p.relative_to(win).parts[0]!='Tour' and 'DoNotShip' not in str(p)]
    for name in ('README.md','Art/README.md','Art/Cover.png','Art/Fonts/nunito-OFL.txt','Art/Fonts/lilitaone-OFL.txt'):
        files.append((root/name,'CleanRush/'+name))
    files.extend((p,'CleanRush/Art/Cards/'+p.name) for p in (root/'Art'/'Cards').glob('*.png'))
    package(out/'CleanRush-Windows.zip',files)

