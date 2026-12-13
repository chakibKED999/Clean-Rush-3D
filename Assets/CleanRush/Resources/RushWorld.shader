Shader "Clean Rush/Painted world"
{
    Properties
    {
        _Haze ("Horizon", Color) = (0.7,0.9,1,1)
        _Fog ("Distance haze", Range(0,1)) = 1
        [Toggle] _Write ("Depth", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Off
            ZWrite [_Write]
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct InputData { float4 vertex:POSITION; fixed4 color:COLOR; };
            struct OutputData { float4 vertex:SV_POSITION; fixed4 color:COLOR; float depth:TEXCOORD0; };
            fixed4 _Haze;
            float _Fog;
            OutputData vert(InputData v) {
                OutputData o;
                o.vertex=UnityObjectToClipPos(v.vertex);
                o.depth=-UnityObjectToViewPos(v.vertex.xyz).z;
                o.color=v.color;
                return o;
            }
            fixed4 frag(OutputData i):SV_Target {
                float f=saturate((i.depth-14.0)/49.0)*_Fog;
                return fixed4(lerp(i.color.rgb,_Haze.rgb,f),i.color.a);
            }
            ENDCG
        }
    }
}

