Shader "MaPhap/SkillInk"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite", 2D) = "white" {}
        _Depth("Extra depth", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex InkVertex
            #pragma fragment InkPixel
            #pragma multi_compile_local _ DOMAIN_SLOPE
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings { COMMON_2D_OUTPUTS half4 color : COLOR; };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Depth;
                #ifdef DOMAIN_SLOPE
                    float _Floor[65];
                    float _Stretch;
                #endif
            CBUFFER_END
            Varyings InkVertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                #ifdef DOMAIN_SLOPE
                    input.positionOS.y -= (1-input.uv.y)*_Depth;
                #endif
                Varyings output = CommonUnlitVertex(input);
                output.color = input.color * unity_SpriteColor;
                return output;
            }

            half4 InkPixel(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                #ifdef DOMAIN_SLOPE
                    // Chỉ kéo chân cảnh xuống sườn dốc. Giữ nguyên nửa trên.
                    float x = saturate(uv.x)*64;
                    int i = min(63,(int)x);
                    float baseY = lerp(_Floor[i],_Floor[i+1],x-i);
                    float height = uv.y - (1-uv.y)*_Stretch;
                    clip(height-baseY);
                    uv.y = height < 0.48 ? 0.48*(height-baseY)/(0.48-baseY) : height;
                #endif
                half4 ink = SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*input.color;
                half grey = dot(ink.rgb,half3(0.213,0.715,0.072));
                half3 pigment = lerp(grey.xxx,ink.rgb,0.74h);
                // Restrict the palette and keep the pale centre of each impact.
                ink.rgb = lerp(pigment,round(pigment*12.0h)/12.0h,0.65h);
                ink.rgb = saturate((ink.rgb - 0.45h)*1.08h + 0.45h);
                ink.a *= lerp(0.68h,1.0h,smoothstep(0.12h,0.58h,ink.a));
                return ink;
            }
            ENDHLSL
        }
    }
}
