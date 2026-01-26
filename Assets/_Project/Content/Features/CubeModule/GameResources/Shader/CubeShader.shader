Shader "Custom/CubeShader"
{
    Properties
    {
        _MainTex ("Atlas Texture", 2D) = "white" {}
        _AtlasSize ("Atlas Size (X,Y)", Vector) = (4,4,0,0)
        _TileIndex ("Tile Index", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _AtlasSize;
            float _TileIndex;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                float2 tileSize = 1.0 / _AtlasSize.xy;

                float tileX = fmod(_TileIndex, _AtlasSize.x);
                float tileY = _AtlasSize.y - 1 - floor(_TileIndex / _AtlasSize.x);

                float2 tileOffset = float2(tileX, tileY) * tileSize;

                float2 uv = tileOffset + (1 - frac(i.uv)) * tileSize;

                return tex2D(_MainTex, uv);
            }
            ENDCG
        }
    }
}
