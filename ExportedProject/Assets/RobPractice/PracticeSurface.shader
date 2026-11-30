Shader "Rob/Practice Surface"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _Color ("Color", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Vertex
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };
            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };
            sampler2D _MainTex;
            fixed4 _Color;

            Varyings vert(Vertex input)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(input.position);
                o.normal = UnityObjectToWorldNormal(input.normal);
                o.uv = input.uv;
                return o;
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float diffuse = saturate(dot(normalize(input.normal), float3(-0.36, 0.64, -0.68)));
                fixed4 color = tex2D(_MainTex, input.uv) * _Color;
                return fixed4(color.rgb * (0.58 + 0.42 * diffuse), color.a);
            }
            ENDCG
        }
    }
}
