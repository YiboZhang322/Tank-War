Shader "Custom/LavaProjectile"
{
    Properties
    {
        _MainTex("Albedo (RGB)", 2D) = "white" {}
        _Color("Color", Color) = (1, 0.3, 0, 1)
            _LavaTex("Lava Texture", 2D) = "white" {}
            _LavaSpeed("Lava Flow Speed", Range(0, 2)) = 0.5
            _LavaScale("Lava Scale", Range(0.1, 5)) = 1.0
                _EmissionColor("Emission Color", Color) = (1, 0.4, 0.1, 1)
                _EmissionIntensity("Emission Intensity", Range(0, 10)) = 3
                _FresnelPower("Fresnel Power", Range(0, 10)) = 3
                _CrackTex("Crack Texture", 2D) = "white" {}
                _CrackColor("Crack Color", Color) = (1, 1, 1, 1)
                _CrackIntensity("Crack Intensity", Range(0, 2)) = 0.5
                    _NoiseTex("Noise Texture", 2D) = "white" {}
                    _NoiseStrength("Noise Strength", Range(0, 1)) = 0.2
                        _PulseSpeed("Pulse Speed", Range(0, 5)) = 1.0
                        _PulseAmount("Pulse Amount", Range(0, 0.1)) = 0.02
    }

        SubShader
                    {
                        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
                        LOD 200

                        CGPROGRAM
                        #pragma surface surf Standard fullforwardshadows vertex:vert
                        #pragma target 3.0

                        sampler2D _MainTex;
                        sampler2D _LavaTex;
                        sampler2D _CrackTex;
                        sampler2D _NoiseTex;

                        fixed4 _Color;
                        fixed4 _EmissionColor;
                        fixed4 _CrackColor;

                        float _LavaSpeed;
                        float _LavaScale;
                        float _EmissionIntensity;
                        float _FresnelPower;
                        float _CrackIntensity;
                        float _NoiseStrength;
                        float _PulseSpeed;
                        float _PulseAmount;

                        struct Input
                        {
                            float2 uv_MainTex;
                            float2 uv_LavaTex;
                            float2 uv_CrackTex;
                            float3 worldNormal;
                            float3 viewDir;
                            float3 worldPos;
                            INTERNAL_DATA
                        };
                        void vert(inout appdata_full v, out Input o)
                        {
                            UNITY_INITIALIZE_OUTPUT(Input, o);
                            float pulse = sin(_Time.y * _PulseSpeed) * _PulseAmount;
                            v.vertex.xyz += v.normal * pulse;
                        }
                        float noise(float2 uv)
                        {
                            return tex2D(_NoiseTex, uv).r;
                        }
                        float2 flowUV(float2 baseUV, float time, float scale)
                        {
                            float2 flowVector = float2(0.5, 0.5); 
                            float phase = frac(time);
                            float2 uv1 = (baseUV * scale) + flowVector * phase;
                            float2 uv2 = (baseUV * scale * 1.2) + flowVector * frac(time + 0.5);
                            float blend = abs((phase - 0.5) * 2);
                            return lerp(uv1, uv2, blend);
                        }

                        void surf(Input IN, inout SurfaceOutputStandard o)
                        {
                            fixed4 mainTex = tex2D(_MainTex, IN.uv_MainTex) * _Color;

                            float time = _Time.y * _LavaSpeed;

                            float2 noiseUV = IN.uv_LavaTex + time * 0.1;
                            float noiseValue = noise(noiseUV) * _NoiseStrength;

                            float2 lavaUV1 = flowUV(IN.uv_LavaTex + noiseValue, time, _LavaScale);
                            float2 lavaUV2 = flowUV(IN.uv_LavaTex - noiseValue, time * 0.7, _LavaScale * 0.8);

                            fixed4 lava1 = tex2D(_LavaTex, lavaUV1);
                            fixed4 lava2 = tex2D(_LavaTex, lavaUV2);
                            fixed4 lava = (lava1 + lava2) * 0.5;

                            fixed4 cracks = tex2D(_CrackTex, IN.uv_CrackTex) * _CrackColor;
                            fixed4 finalColor = mainTex;
                            finalColor.rgb = lerp(finalColor.rgb, lava.rgb, lava.a);
                            finalColor.rgb = lerp(finalColor.rgb, cracks.rgb * _CrackColor, cracks.a * _CrackIntensity);
                            float fresnel = dot(IN.worldNormal, IN.viewDir);
                            fresnel = pow(1.0 - fresnel, _FresnelPower);
                            float emission = (lava.r + lava.g) * 0.5 + fresnel;
                            fixed3 emissionColor = _EmissionColor.rgb * emission * _EmissionIntensity;

                            o.Albedo = finalColor.rgb;
                            o.Emission = emissionColor;
                            o.Alpha = finalColor.a;
                            o.Metallic = 0.1;
                            o.Smoothness = 0.2;
                        }
                        ENDCG
                    }

                        FallBack "Diffuse"
}