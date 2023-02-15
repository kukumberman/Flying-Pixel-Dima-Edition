Shader "Dima/UI/Vignette"
{
    Properties
    {
        [PerRendererData]
        _MainTex("Texture", 2D) = "white" {}
        
        _Radius("Radius", Range(0, 1)) = 0.5
        _Softness("Softness", Range(0, 1)) = 0.5
        _Color("Tint", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            float _Radius;
            float _Softness;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float vignette = 1;
                float distanceFromCenter = distance(i.uv, float2(0.5, 0.5));
                vignette = smoothstep(_Radius - _Softness, _Radius, distanceFromCenter);
                fixed4 col = vignette * _Color;
                return col;
            }
            ENDCG
        }
    }
}