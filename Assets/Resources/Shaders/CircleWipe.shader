// Full-screen black overlay with a transparent circle in the middle.
// Kept under Resources so Shader.Find works in builds.
Shader "FerryPuzzle/CircleWipe"
{
    Properties
    {
        [HideInInspector] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0, 0, 0, 1)
        _Radius ("Radius", Float) = 1        // in screen heights, from the centre
        _Aspect ("Aspect", Float) = 0.5625   // screen width / height
    }
    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Radius;
            float _Aspect;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float d = length((i.uv - 0.5) * float2(_Aspect, 1));
                float edge = fwidth(d);
                fixed4 c = _Color;
                c.a *= smoothstep(_Radius - edge, _Radius + edge, d); // 0 inside the circle, 1 outside
                return c;
            }
            ENDCG
        }
    }
}
