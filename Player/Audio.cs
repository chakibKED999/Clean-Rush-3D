using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace CleanRush.Desktop {
    // Short queued PCM buffers keep effects polyphonic without another runtime.
    sealed unsafe class Audio : IDisposable {
        [StructLayout(LayoutKind.Sequential,Pack=2)]
        struct Format {
            public ushort tag,channels;
            public uint rate,bytes;
            public ushort block,bits,extra;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct Header {
            public IntPtr data;public uint length,recorded;public UIntPtr user;
            public uint flags,loops;public IntPtr next;public UIntPtr reserved;
        }
        [DllImport("winmm.dll")]static extern int waveOutOpen(out IntPtr wave,int index,ref Format format,IntPtr cb,IntPtr instance,int flags);
        [DllImport("winmm.dll")]static extern int waveOutPrepareHeader(IntPtr wave,IntPtr data,int size);
        [DllImport("winmm.dll")]static extern int waveOutWrite(IntPtr wave,IntPtr data,int size);
        [DllImport("winmm.dll")]static extern int waveOutUnprepareHeader(IntPtr wave,IntPtr data,int size);
        [DllImport("winmm.dll")]static extern int waveOutReset(IntPtr wave);
        [DllImport("winmm.dll")]static extern int waveOutClose(IntPtr wave);
        const int Size=640;
        readonly IntPtr[] buffers=new IntPtr[3];
        IntPtr wave;
        readonly Sounds bank=new Sounds();
        sealed class Voice {public float[] samples;public int cursor;}
        readonly List<Voice> voices=new List<Voice>();
        int music;
        public Audio(Game game) {
            var format=new Format{tag=1,channels=1,rate=Sounds.Rate,bytes=Sounds.Rate*2,block=2,bits=16};
            if(waveOutOpen(out wave,-1,ref format,IntPtr.Zero,IntPtr.Zero,0)!=0){wave=IntPtr.Zero;return;}
            for(int i=0;i<buffers.Length;i++){
                IntPtr mem=buffers[i]=Marshal.AllocHGlobal(sizeof(Header)+Size*2);
                *(Header*)mem=new Header{data=mem+sizeof(Header),length=Size*2};
                if(waveOutPrepareHeader(wave,mem,sizeof(Header))!=0){Dispose();return;}
            }
            game.Play=cue=>{if(voices.Count<25)voices.Add(new Voice{samples=bank.Clips[cue]});};
        }
        public void Pump(bool mute){
            if(wave==IntPtr.Zero)return;
            if(mute)voices.Clear();
            foreach(IntPtr mem in buffers){
                Header* h=(Header*)mem;
                if((h->flags&16)!=0)continue;
                short* dest=(short*)h->data;
                for(int i=0;i<Size;i++){
                    float v=mute?0:bank.Music[music++%bank.Music.Length];
                    for(int j=voices.Count-1;j>=0;j--){
                        var s=voices[j];v+=s.samples[s.cursor++];
                        if(s.cursor==s.samples.Length)voices.RemoveAt(j);
                    }
                    dest[i]=(short)(M.Clamp(v,-1,1)*30800);
                }
                waveOutWrite(wave,mem,sizeof(Header));
                if(music>=bank.Music.Length)music%=bank.Music.Length;
            }
        }
        public void Dispose(){
            if(wave==IntPtr.Zero)return;
            waveOutReset(wave);
            foreach(var mem in buffers)if(mem!=IntPtr.Zero){
                waveOutUnprepareHeader(wave,mem,sizeof(Header));Marshal.FreeHGlobal(mem);
            }
            waveOutClose(wave);wave=IntPtr.Zero;
        }
    }
}

