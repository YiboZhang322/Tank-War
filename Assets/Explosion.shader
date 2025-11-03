Shader "Custom/Particles/Explosion"
{
    Properties
    {
        _MainTex("Particle Texture", 2D) = "white" {}
        _TintColor("Tint Color", Color) = (1, 0.5, 0, 1)
            _NoiseTex("Noise Texture", 2D) = "white" {}
            _NoiseStrength("Noise Strength", Range(0, 1)) = 0.3
            _NoiseSpeed("Noise Speed", Range(0, 5)) = 1.0
                _EmissionColor("Emission Color", Color) = (1, 0.3, 0, 1)
                _EmissionIntensity("Emission Intensity", Range(0, 20)) = 8
                _DissolveEdge("Dissolve Edge", Range(0, 0.3)) = 0.1
                _DissolveEdgeColor("Edge Color", Color) = (1, 1, 0.5, 1)
                _UVScrollSpeed("UV Scroll Speed", Float) = 1.0
                _UVRandomize("UV Randomize", Range(0, 1)) = 0.5
                _SoftParticlesFactor("Soft Particles Factor", Range(0, 3)) = 1.0
    }

        Category
            {
                Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
                Blend SrcAlpha OneMinusSrcAlpha
                ColorMask RGB
                Cull Off Lighting Off ZWrite Off

                SubShader
                {
                    Pass
                    {
                        CGPROGRAM
                        #pragma vertex vert
                        #pragma fragment frag
                        #pragma target 2.0
                        #pragma multi_compile_particles
                        #pragma multi_compile_fog

                        #include "UnityCG.cginc"

                        sampler2D _MainTex;
                        sampler2D _NoiseTex;
                        sampler2D_float _CameraDepthTexture;

                        fixed4 _TintColor;
                        fixed4 _EmissionColor;
                        fixed4 _DissolveEdgeColor;

                        float _NoiseStrength;
                        float _NoiseSpeed;
                        float _EmissionIntensity;
                        float _DissolveEdge;
                        float _UVScrollSpeed;
                        float _UVRandomize;
                        float _SoftParticlesFactor;

                        struct appdata_t
                        {
                            float4 vertex : POSITION;
                            fixed4 color : COLOR;
                            float2 texcoord : TEXCOORD0;
                            float4 randomSeed : TEXCOORD1;
                        };

                        struct v2f
                        {
                            float4 vertex : SV_POSITION;
                            fixed4 color : COLOR;
                            float2 texcoord : TEXCOORD0;
                            float2 noiseUV : TEXCOORD1;
                            #ifdef SOFTPARTICLES_ON
                            float4 projPos : TEXCOORD2;
                            #endif
                            UNITY_FOG_COORDS(3)
                        };

                        float4 _MainTex_ST;
                        float4 _NoiseTex_ST;

                        v2f vert(appdata_t v)
                        {
                            v2f o;
                            o.vertex = UnityObjectToClipPos(v.vertex);

                            #ifdef SOFTPARTICLES_ON
                            o.projPos = ComputeScreenPos(o.vertex);
                            COMPUTE_EYEDEPTH(o.projPos.z);
                            #endif
                            float2 baseUV = v.texcoord;
                            float randomOffset = v.randomSeed.x * _UVRandomize;
                            baseUV.x += _Time.y * _UVScrollSpeed + randomOffset;

                            o.texcoord = TRANSFORM_TEX(baseUV, _MainTex);
                            o.noiseUV = TRANSFORM_TEX(baseUV, _NoiseTex);
                            o.color = v.color * _TintColor;

                            UNITY_TRANSFER_FOG(o, o.vertex);
                            return o;
                        }

                        fixed4 frag(v2f i) : SV_Target
                        {
                            #ifdef SOFTPARTICLES_ON
                            float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
                            float partZ = i.projPos.z;
                            float fade = saturate(_SoftParticlesFactor * (sceneZ - partZ));
                            i.color.a *= fade;
                            #endif
                            fixed4 mainTex = tex2D(_MainTex, i.texcoord);

                            float2 noiseUV = i.noiseUV;
                            noiseUV.x += _Time.y * _NoiseSpeed * 0.5;
                            noiseUV.y += _Time.y * _NoiseSpeed * 0.3;
                            fixed noise = tex2D(_NoiseTex, noiseUV).r;

                            float2 distortedUV = i.texcoord + (noise - 0.5) * _NoiseStrength;
                            fixed4 distortedTex = tex2D(_MainTex, distortedUV);
                            fixed4 col = mainTex * distortedTex;
                            col *= i.color;
                            float dissolve = col.a;
                            float edge = smoothstep(0, _DissolveEdge, dissolve);
                            float innerEdge = smoothstep(_DissolveEdge * 0.5, _DissolveEdge, dissolve);
                            fixed3 edgeGlow = _DissolveEdgeColor.rgb * (1.0 - innerEdge) * _EmissionIntensity;
                            fixed3 emission = _EmissionColor.rgb * col.rgb * _EmissionIntensity;
                            col.rgb = col.rgb + emission + edgeGlow;
                            col.a *= edge;

                            UNITY_APPLY_FOG(i.fogCoord, col);
                            return col;
                        }
                        ENDCG
                    }
                }
            }
}