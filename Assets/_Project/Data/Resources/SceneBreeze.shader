Shader "MaPhap/SceneBreeze"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite", 2D) = "white" {}
        _CloudBand("Cloud band", 2D) = "black" {}
        _Wind("Motion", Vector) = (0,0,0,0)
        _Area("UV bounds", Vector) = (0,0,1,1)
        _WaterTop("Waterline", Float) = 4096
        _Detail("Character detail", Float) = 0
        _Haze("Haze", Float) = 0
        _Sun("Sunlight", Color) = (1,1,1,1)
        _Shade("Shade", Color) = (1,1,1,1)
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
            #pragma target 3.5
            #pragma vertex WindVertex
            #pragma fragment WindPixel
            #pragma multi_compile_local _ CLOUD_BAND CLOUD_LIGHT STILL_SPRITE STREAM
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };
            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
                float2 bend : TEXCOORD2;
            };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"
            TEXTURE2D(_CloudBand);
            SAMPLER(sampler_CloudBand);
            CBUFFER_START(UnityPerMaterial)
                float4 _Wind;
                float4 _Area;
                float _WaterTop;
                float _Haze;
                float _Detail;
                half4 _Sun;
                half4 _Shade;
            CBUFFER_END

            Varyings WindVertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                float2 motion = 0;
                #if !defined(CLOUD_BAND) && !defined(CLOUD_LIGHT) && !defined(STILL_SPRITE) && !defined(STREAM)
                    // Cùng một cơn gió truyền từ trái sang phải, cỏ đáp ứng nhanh hơn cây.
                    float t = _Time.y;
                    float phase = _Wind.x;
                    float h = saturate((input.uv.y-_Area.y)/_Area.w);
                    float gust = 0.56*sin(t*1.48-phase) + 0.29*sin(t*2.37-phase*1.7)
                        + 0.15*sin(t*0.74+phase);
                    float flex = sin(t*3.7-phase*2.3);
                    input.positionOS.x += h*gust*_Wind.y;
                    motion = float2(gust,flex)*_Wind.z*unity_SpriteProps.x;
                #endif
                Varyings output = CommonUnlitVertex(input);
                output.color = input.color * unity_SpriteColor;
                output.bend = motion;
                return output;
            }

            // Giữ phần giữa texel phẳng, chỉ nội suy dải biên rộng một pixel màn hình.
            // Cả nền lẫn vật thể dùng cùng quy tắc khi camera đi qua vị trí lẻ.
            half4 SamplePixelArt(float2 uv)
            {
                uint width, height;
                _MainTex.GetDimensions(width, height);
                float2 size = float2(width, height);
                float2 p = uv * size;
                float2 span = max(fwidth(p), 0.001);
                // Tâm texel ngoài cùng của từng khung. Không lấy màu từ khung kế bên.
                float2 lo = _Area.xy * size + 0.5;
                float2 hi = (_Area.xy + _Area.zw) * size - 0.5;
                float2 inv = rcp(size);
                // Chỉ lấy thêm mẫu khi nhiều texel nằm trong một pixel (ảnh nền thu nhỏ).
                UNITY_BRANCH if (max(span.x, span.y) > 1.25)
                {
                    float2 d = min(span * (0.25 - 0.04*_Detail), 1.25);
                    float4 taps = clamp(float4(p - d, p + d), lo.xyxy, hi.xyxy) * inv.xyxy;
                    half4 a = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, taps.xy, 0);
                    half4 b = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, taps.zy, 0);
                    half4 c = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, taps.xw, 0);
                    half4 e = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, taps.zw, 0);
                    return (a+b+c+e)*0.25h;
                }
                float2 edge = floor(p + 0.5);
                float2 at = edge + clamp((p - edge) / min(span * (1.12 - 0.32*_Detail), 1.0), -0.5, 0.5);
                return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, clamp(at, lo, hi) * inv, 0);
            }

            half4 WindPixel(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                #ifdef STREAM
                    float2 px = uv * _Wind.xy;
                    float mask = step(_Wind.z,px.x) * step(px.x,_Wind.w) * step(px.y,_WaterTop);
                    float t = _Time.y;
                    float wave = 0.95*sin(px.x*0.092-t*2.1)+0.47*sin(px.x*0.19+t*1.56);
                    float2 delta = float2(0.7*sin(0.28*px.y-t*1.4),wave);
                    half4 water = SamplePixelArt(uv + mask*delta/_Wind.xy);
                    float row = floor((px.y + wave)*0.5);
                    float glint = sin(px.x*0.125 + row*7.7 - t*1.8) + sin(px.x*0.044 - row*1.3 - t);
                    water.rgb += mask * smoothstep(1.56,1.96,glint) * half3(0.19,0.21,0.16);
                    return water*input.color;
                #elif defined(STILL_SPRITE)
                    half4 art = SamplePixelArt(uv);
                    art.rgb = saturate(art.rgb + _Detail*0.11h*(art.rgb-0.45h));
                    return art*input.color;
                #elif defined(CLOUD_BAND) || defined(CLOUD_LIGHT)
                    #if defined(CLOUD_LIGHT)
                        // Nền xa chiếm trọn màn hình. Một mẫu tuyến tính và một tầng mây trên máy yếu.
                        half4 scene = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_LinearClamp, uv, 0);
                    #else
                        half4 scene = SamplePixelArt(uv);
                    #endif
                    half haze = (1.0h - smoothstep(.16h, .68h, uv.y)) * _Haze;
                    scene.rgb = lerp(scene.rgb, _Shade.rgb, haze);
                    // Hai dải mây khác tốc độ, không cuộn cả ảnh làng.
                    float high = (uv.y-_Wind.x)*_Wind.y;
                    if (high > 0 && high < 1)
                    {
                        float2 farUV = float2(uv.x*1.72-_Time.y*0.0031,high*1.75-0.65);
                        float2 nearUV = float2(uv.x*2.45-_Time.y*0.0074+0.38,high*1.55);
                        half4 a = SAMPLE_TEXTURE2D(_CloudBand,sampler_CloudBand,farUV);

                        half mask = 1;
                        // Tránh phủ mây lên rừng, tán trúc, vách núi và lầu chuông ở xa.
                        if (_Wind.z > 0.5) mask = smoothstep(0.22,0.58,scene.b);
                        if (_Wind.z > 1.5) mask *= smoothstep(0.42,0.68,scene.g);
                        if (_Wind.w > 0.5) mask *= smoothstep(0.047,0.065,abs(uv.x-0.774));
                        scene.rgb = lerp(scene.rgb,lerp(_Shade.rgb,_Sun.rgb,a.r),mask*a.a*_Sun.a);
                        #if defined(CLOUD_BAND)
                            half4 b = SAMPLE_TEXTURE2D(_CloudBand,sampler_CloudBand,nearUV);
                            scene.rgb = lerp(scene.rgb,lerp(_Shade.rgb,_Sun.rgb,b.r),mask*b.a*_Shade.a);
                        #endif
                    }
                    return scene*input.color;
                #else
                    float2 local = saturate((uv-_Area.xy)/_Area.zw);
                    float height = local.y;
                    float tip = saturate((height-_Wind.w)/(1-_Wind.w));
                    float curve = tip*tip*(1.4-0.4*tip);
                    // Bù chuyển dịch ở phần thân. Cổ rễ không rời mặt đất.
                    float wave = input.bend.x*(height-curve) - input.bend.y*curve*(1-curve)*0.48;
                    uv.x += wave*_Area.z;
                    uv.x = clamp(uv.x, _Area.x, _Area.x+_Area.z);
                    return SamplePixelArt(uv)*input.color;
                #endif
            }
            ENDHLSL
        }
    }
}
