using System;
using System.Collections.Generic;
using static CleanRush.M;

namespace CleanRush {
    // Original chip-marimba score, rubber squeaks and water sounds. 22.05 kHz mono.
    public sealed class Sounds {
        public const int Rate=22050;
        public readonly Dictionary<Cue,float[]> Clips=new Dictionary<Cue,float[]>();
        public readonly float[] Music;
        readonly Random random=new Random(13);
        public Sounds() {
            Clips[Cue.Tap]=Slide(480,842,.075f,.21f);
            Clips[Cue.Pick]=Tune(.075f,.44f,79,86,91);
            Clips[Cue.Scan]=Tune(.092f,.29f,74,81,86,90,93);
            Clips[Cue.Spray]=Slide(828,176,.23f,.18f,.69f);
            Clips[Cue.Stun]=Slide(320,1120,.3f,.16f,.22f);
            Clips[Cue.Warn]=Tune(.089f,.29f,56,56);
            Clips[Cue.Ouch]=Slide(366,74,.32f,.28f,.17f);
            Clips[Cue.Heal]=Tune(.102f,.37f,72,76,79,84);
            Clips[Cue.Hop]=Slide(213,631,.167f,.115f);
            Clips[Cue.Clear]=Tune(.12f,.45f,72,76,79,84,0,83,81,86,91);
            Clips[Cue.Lost]=Tune(.215f,.39f,65,62,58,53);
            Clips[Cue.Pull]=Slide(122,164,.36f,.05f,.57f);
            const float beat=.162f;
            Music=new float[(int)(128*beat*Rate)];
            int[] bass={50,45,47,43,50,45,43,45};
            int[] tune={74,0,78,0,81,0,0,83,0,81,78,0,76,0,0,0,
                73,0,76,0,81,0,78,0,0,76,0,73,0,0,0,0,
                71,0,0,74,0,78,0,81,0,83,81,0,78,0,0,0,
                79,0,78,0,74,0,71,0,0,74,0,0,0,0,0,0};
            for(int i=0;i<128;i++){
                int root=bass[i/16];
                if(i%4==0)Pluck(Music,beat*i,root+(i%8==4?7:0),.067f,.365f);
                if(i%4==2)Pluck(Music,beat*i,root+12,.031f,.167f);
                if(tune[i%64]>0)Pluck(Music,beat*i,tune[i%64]-(i>=64?12:0),.045f,.3f);
                if(i%8==4||i%4==2){
                    int start=(int)(i*beat*Rate);
                    for(int j=0;j<1100;j++)Music[start+j]+=(float)(random.NextDouble()-.5)*.049f*(1-j/1100f);
                }
            }
        }
        static void Pluck(float[] wave,float start,int key,float volume,float length) {
            float frequency=440*(float)Math.Pow(2,(key-69)/12f);
            int first=(int)(start*Rate);
            for(int i=0;i<length*Rate&&first+i<wave.Length;i++){
                float t=(float)i/Rate;float a=t*frequency*Tau;
                float envelope=Clamp(t*285)*(float)Math.Exp(-4.25*t/length)*Clamp((length-t)*180);
                wave[first+i]+=volume*envelope*(Sin(a)+.31f*Sin(a*2.01f)+.144f*Sin(a*3.03f));
            }
        }
        static float[] Tune(float beat,float level,params int[] keys) {
            var wave=new float[(int)(Rate*beat*(keys.Length+3))];
            for(int j=0;j<keys.Length;j++)if(keys[j]>0)Pluck(wave,beat*j,keys[j],level,beat*3.46f);
            return wave;
        }
        float[] Slide(float from,float to,float duration,float volume,float noise=0) {
            var wave=new float[(int)(duration*Rate)];float phase=0,air=0;
            for(int i=0;i<wave.Length;i++){
                float u=(float)i/wave.Length;
                phase+=Tau/Rate*(from+(to-from)*u);
                air=.7f*air+.3f*(float)(random.NextDouble()*2-1);
                wave[i]=volume*Clamp(38*u)*(1-u)*((1-noise)*Sin(phase)+noise*air);
            }
            return wave;
        }
    }
}

