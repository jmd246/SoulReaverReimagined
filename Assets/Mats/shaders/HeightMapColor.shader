Shader "Custom/HeightMapColor"
{
    Properties
    {
        _HeightMap("Height Map", 2D) = "white" {}
        _LowColor("Low Color", Color) = (0,0,1,1)
        _MidColor("Mid Color", Color) = (0,1,0,1)
        _HighColor("High Color", Color) = (1,1,1,1)
        _HeightScale("Height Scale", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            sampler2D _HeightMap;
            float4 _LowColor;
            float4 _MidColor;
            float4 _HighColor;
            float _HeightScale;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Sample height map
                float h = tex2D(_HeightMap, i.uv).r * _HeightScale;
                
                // Smooth color blending: low -> mid -> high
                float3 color;
                if(h < 0.5)
                    color = lerp(_LowColor.rgb, _MidColor.rgb, h / 0.5);
                else
                    color = lerp(_MidColor.rgb, _HighColor.rgb, (h - 0.5) / 0.5);

                // Lambert directional lighting
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float NdotL = max(0, dot(i.worldNormal, lightDir));
                color *= NdotL;

                return float4(color, 1.0);
            }
            ENDCG
        }
    }
}
