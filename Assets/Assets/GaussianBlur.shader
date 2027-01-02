
Shader "Custom/GaussianBlur" {
    Properties {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Blur ("Blur Intensity", float) = 0
    }

    SubShader {
        Tags {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Blur;

            static const float weights[5] = {
                1, 4, 6, 4, 1
            };

            v2f vert(appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                float2 texel = _MainTex_TexelSize.xy * _Blur;

                float3 colorSum = 0;
                float alphaSum = 0;
                float weightSum = 0;

                [unroll]
                for (int y = -2; y <= 2; y++) {
                    [unroll]
                    for (int x = -2; x <= 2; x++) {
                        float weight = weights[x + 2] * weights[y + 2];

                        float2 offset = float2(x, y) * texel;

                        float4 sampleColor = tex2D(
                            _MainTex,
                            i.uv + offset
                        );

                        colorSum += sampleColor.rgb * sampleColor.a * weight;
                        alphaSum += sampleColor.a * weight;
                        weightSum += weight;
                    }
                }

                float alpha = alphaSum / weightSum;
                float3 rgb = colorSum / max(alphaSum, 0.0001);

                return float4(rgb, alpha) * i.color;
            }
            ENDHLSL
        }
    }
}