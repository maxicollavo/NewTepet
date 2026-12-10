// Portal de donde sale el laser del nivel 4 (va en el cubo del agujero del baston).
// El remolino se dibuja en la cara que mira al frente del cubo (plano XY local).
Shader "Tepet/PortalLaser"
{
    Properties
    {
        [HDR] _ColorBorde ("Color remolino", Color) = (2.6, 0.25, 0, 1)
        [HDR] _ColorCentro ("Color centro", Color) = (2, 1.1, 0, 1)
        _Fondo ("Fondo", Color) = (0.03, 0.005, 0, 1)
        _Velocidad ("Velocidad giro", Float) = 1.2
        _Brazos ("Brazos", Float) = 3
        _Torsion ("Torsion", Float) = 2.5
        _TamCentro ("Tamano centro", Range(1, 30)) = 10
        _Borde ("Brillo borde", Range(0, 2)) = 0.6
        _Pulso ("Velocidad pulso", Float) = 2
        _Intensidad ("Intensidad", Range(0, 4)) = 1.3
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Name "Unlit"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _ColorBorde, _ColorCentro, _Fondo;
                float _Velocidad, _Brazos, _Torsion, _TamCentro, _Borde, _Pulso, _Intensidad;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 posOS : TEXCOORD0; };

            Varyings vert (Attributes i)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.posOS = i.positionOS.xyz;
                return o;
            }

            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float ruido(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y);
            }

            half4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y;
                float2 uv = i.posOS.xy * 2.0;                 // cubo de Unity: -1..1
                float r = length(uv);
                float a = atan2(uv.y, uv.x);

                // remolino: brazos en espiral que giran hacia adentro
                float espiral = sin(_Brazos * a + _Torsion * log(r + 0.02) * 3.0 + t * _Velocidad * 3.0);
                espiral = smoothstep(-0.2, 1.0, espiral);
                float n = ruido(float2(a * 2.0 + t * _Velocidad, r * 6.0 - t * 1.5));
                float remolino = espiral * (0.55 + 0.45 * n) * smoothstep(0.05, 0.35, r) * (1.0 - smoothstep(0.85, 1.4, r));

                // centro de donde sale el rayo
                float pulso = 0.85 + 0.15 * sin(t * _Pulso * 6.2831);
                float centro = exp(-r * r * _TamCentro) * pulso;

                // borde cuadrado que brilla (encaja en el agujero)
                float borde = smoothstep(0.7, 1.0, max(abs(uv.x), abs(uv.y))) * _Borde;

                float3 col = _Fondo.rgb;
                col += _ColorBorde.rgb * remolino;
                col += _ColorCentro.rgb * centro * 1.5;
                col += _ColorBorde.rgb * borde * (0.7 + 0.3 * n);
                return half4(col * _Intensidad, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
