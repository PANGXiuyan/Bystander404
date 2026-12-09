Shader "Bystander404/Paper Lantern Glow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Glow ("Switch glow", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _Color;
            float _Glow;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color * _Color;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 paper = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                // Only the golden paper in the shade responds, leaving the purple pole intact.
                half shade = smoothstep(0.08, 0.35, paper.r - paper.b)
                    * smoothstep(0.1, 0.32, paper.g);
                half3 inactive = paper.rgb * lerp(0.64, 0.25, shade);
                half3 illuminated = paper.rgb + shade * half3(0.14, 0.07, 0.018);
                return half4(lerp(inactive, illuminated, _Glow) * input.color.rgb, paper.a * input.color.a);
            }
            ENDHLSL
        }
    }
}
