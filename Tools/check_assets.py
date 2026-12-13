"""Verify world data and Unity GUIDs without installing the editor. Use --meta when adding sources."""
from pathlib import Path
import sys,hashlib,gzip,struct,json,math
root=Path(__file__).resolve().parents[1]
assets=root/'Assets'
res=assets/'CleanRush'/'Resources'
main='3d3fd6a99178302bb631ce52ce0a1ea7'
scene='31f6fb92c65b25d4899da695eecfaa05'
guids=set()
for p in assets.rglob('*'):
    if p.suffix=='.meta':continue
    path=p.relative_to(assets).as_posix()
    guid={'CleanRush/Runtime/CleanRushGame.cs':main,'Scenes/CleanRush.unity':scene}.get(path,hashlib.sha256(path.encode()).hexdigest()[:32])
    meta=p.with_name(p.name+'.meta')
    if '--meta' in sys.argv and not meta.exists():
        header='fileFormatVersion: 2\nguid: '+guid+'\n'
        if p.is_dir():header+='folderAsset: yes\n'
        kind={'.cs':'MonoImporter','.shader':'ShaderImporter','.bytes':'TextScriptImporter'}.get(p.suffix,'DefaultImporter')
        body=kind+':\n  externalObjects: {}\n'
        if kind=='MonoImporter':
            body+='  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n'
        if kind=='ShaderImporter':body+='  defaultTextures: []\n  nonModifiableTextures: []\n'
        body+='  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
        meta.write_text(header+body)
    actual=meta.read_text().split('guid: ')[1].splitlines()[0]
    assert actual not in guids and len(actual)==32,path
    guids.add(actual)
assert main in guids and scene in guids
assert main in (assets/'Scenes'/'CleanRush.unity').read_text()
settings=(root/'ProjectSettings'/'EditorBuildSettings.asset').read_text()
assert scene in settings and 'Assets/Scenes/CleanRush.unity' in settings
print(len(guids),'distinct GUIDs. Scene and script linked.')
manifest=json.loads((root/'Packages'/'manifest.json').read_text())['dependencies']
lock=json.loads((root/'Packages'/'packages-lock.json').read_text())['dependencies']
assert all(lock[k]['version']==v for k,v in manifest.items())
for k,dep in lock.items():
    assert dep['source']=='builtin'
    assert all(k in lock for k in dep['dependencies'])
for name in ['Cast','Beach','Forest','Jungle','River','Falls','City']:
    assert (root/'Art'/(name+'.blend')).stat().st_size>10000
    with gzip.open(res/(name+'.bytes')) as f:
        assert f.read(4)==b'CR03'
        def count():return struct.unpack('<i',f.read(4))[0]
        def string():return f.read(f.read(1)[0]).decode()
        marks=[]
        for j in range(count()):
            marks.append(string());pt=struct.unpack('<4f',f.read(16));assert all(math.isfinite(v) for v in pt)
        if name!='Cast':assert marks.count('start')==1 and marks.count('trash')>=9
        tris=0;names=[]
        for j in range(count()):
            key=string();assert key not in names;names.append(key)
            n=count();assert n%3==0 and n>0
            tris+=n//3
            data=f.read(n*16);assert len(data)==n*16
            for x,y,z,c in struct.iter_unpack('<fffI',data):
                assert all(abs(v)<200 for v in (x,y,z)) and c>>24==255
        assert not f.read(1)
        print(name,len(names),'meshes,',tris,'triangles,',len(marks),'markers')

