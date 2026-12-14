// Replacement for the old "BeatSaber/Uber" shader the pillow bundles were authored with.
// Property names match Uber so existing materials keep their values when the shader is swapped at runtime.
// Lighting is self-contained (fixed light dir/color + ambient), like Uber, so it doesn't depend on scene lights.
// The pass has no LightMode tag, so URP draws it as SRPDefaultUnlit.
Shader "CustomPillows/PillowLit"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _AlbedoColor ("Albedo Color", Color) = (1,1,1,1)
        _MainTex ("Albedo", 2D) = "white" {}
        _DetailAlbedoMap ("Detail Albedo", 2D) = "white" {}
        [Enum(UV0,0,UV1,1)] _UVSec ("UV Set for detail map", Float) = 0
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Float) = 1
        _LightColor ("Light Color", Color) = (1,1,1,1)
        _LightDir ("Light Direction", Vector) = (0,1,1,0)
        _AmbientLight ("Ambient Light", Color) = (0.25,0.25,0.25,1)
        _Mode ("Mode (0 opaque, 1 cutout)", Float) = 0
        _Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
        _Glow ("Glow (alpha output)", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Culling ("Culling", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            Cull [_Culling]
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma target 3.5

            #include "UnityCG.cginc"

            sampler2D _MainTex;        float4 _MainTex_ST;
            sampler2D _DetailAlbedoMap; float4 _DetailAlbedoMap_ST;
            sampler2D _BumpMap;
            float _BumpScale;
            fixed4 _Color;
            fixed4 _AlbedoColor;
            fixed4 _LightColor;
            float4 _LightDir;
            fixed4 _AmbientLight;
            float _Mode;
            float _Cutoff;
            float _Glow;
            float _UVSec;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float2 uv : TEXCOORD0;
                float2 uv1 : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldTangent : TEXCOORD2;
                float3 worldBitangent : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv.xy = TRANSFORM_TEX(v.uv, _MainTex);
                o.uv.zw = TRANSFORM_TEX(_UVSec > 0.5 ? v.uv1 : v.uv, _DetailAlbedoMap);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldTangent = UnityObjectToWorldDir(v.tangent.xyz);
                o.worldBitangent = cross(o.worldNormal, o.worldTangent) * v.tangent.w * unity_WorldTransformParams.w;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 albedo = tex2D(_MainTex, i.uv.xy) * _Color * _AlbedoColor;
                albedo.rgb *= tex2D(_DetailAlbedoMap, i.uv.zw).rgb;

                if (_Mode > 0.5) clip(albedo.a - _Cutoff);

                float3 tn = UnpackNormal(tex2D(_BumpMap, i.uv.xy));
                tn.xy *= _BumpScale;
                tn = normalize(tn);
                float3 n = normalize(tn.x * i.worldTangent + tn.y * i.worldBitangent + tn.z * i.worldNormal);

                float ndl = saturate(dot(n, normalize(_LightDir.xyz)));
                fixed3 col = albedo.rgb * (_AmbientLight.rgb + _LightColor.rgb * ndl);

                return fixed4(col, _Glow);
            }
            ENDCG
        }
    }
}
