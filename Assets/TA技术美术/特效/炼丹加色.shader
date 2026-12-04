// 丹炉特效用的极简加色（Additive）无光照 Shader。
// 只做三件事：采样贴图 × 顶点色 × 叠加色调 × 强度，混合模式 SrcAlpha/One。
// UI（RawImage）、粒子（ParticleSystemRenderer）、自制网格（涟漪环）都能共用。
Shader "狸奴丹坊/炼丹加色"
{
    Properties
    {
        _MainTex ("贴图", 2D) = "white" {}
        _Color ("叠加色", Color) = (1, 1, 1, 1)
        _Intensity ("强度", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
        }

        Blend SrcAlpha One
        ZWrite Off
        Cull Off
        Lighting Off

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
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Intensity;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * i.color;
                c.rgb *= _Intensity;
                return c;
            }
            ENDCG
        }
    }

    Fallback "Sprites/Default"
}
