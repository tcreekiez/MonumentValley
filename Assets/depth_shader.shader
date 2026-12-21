// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Depth_shader"
{
    Properties
    {
        _Depth ("depth", float)=0.5
        _OutTex("OutTex",2D)="black"{}
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            float4 vert (float4 vertex : POSITION) : SV_POSITION
            {
                return UnityObjectToClipPos(vertex);
            }
            
            fixed _Depth;
            sampler2D _OutTex;

            
            fixed frag (float4 pos:SV_POSITION) : SV_Target
            {
                fixed col = tex2D(_OutTex, pos.xy);
                return _Depth;
            }
            ENDCG
        }
    }
}