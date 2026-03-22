//// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'
//
//Shader "UI/UIBlurEffect" {
//
//		Properties{
//			_MainTex("Base (RGB)", 2D) = "white" {}
//	
//			_TextureSizeX("_TextureSizeX",Float) = 1920
//			_TextureSizeY("_TextureSizeY",Float) = 1080
//			_Black("_Black",Float) = 1
//
//			//取值半径
//			_BlurRadius("_BlurRadius",Range(1,15)) = 1
//
//			_StencilComp("Stencil Comparison", Float) = 8
//			_Stencil("Stencil ID", Float) = 0
//			_StencilOp("Stencil Operation", Float) = 0
//			_StencilWriteMask("Stencil Write Mask", Float) = 255
//			_StencilReadMask("Stencil Read Mask", Float) = 255
//
//			_ColorMask("Color Mask", Float) = 15
//
//		}
//
//		CGINCLUDE
//
//#include "UnityCG.cginc"  
//
//		sampler2D _MainTex;
//
//		uniform half4 _MainTex_TexelSize;
//		uniform float _blurSize;
//  
//		int _BlurRadius;
//		float _TextureSizeX;
//		float _TextureSizeY;
//		float _Black;
//
//		// weight curves  
//		static const half curve[4] = { 0.0205, 0.0855, 0.232, 0.324 };
//		static const half4 coordOffs = half4(1.0h, 1.0h, -1.0h, -1.0h);
//
//		struct v2f_withBlurCoordsSGX
//		{
//			float4 pos : SV_POSITION;
//			half2 uv : TEXCOORD0;
//			half4 offs[3] : TEXCOORD1;
//		};
//
//
//		float4 GetBlurColor(float2 uv)
//		{
//
//			float spaceX = 1.0 / _TextureSizeX; //算出一个像素的空间
//			float spaceY = 1.0 / _TextureSizeY; //算出一个像素的空间
//
//			int count = _BlurRadius * 2 + 1; //取值范围
//			count *= count;
//
//			//将以自己为中心，周围半径的所有颜色相加，然后除以总数，求得平均值
//			float4 colorTmp = float4(0, 0, 0, 0);
//			for (int x = -_BlurRadius; x <= _BlurRadius; x++)
//			{
//				for (int y = -_BlurRadius; y <= _BlurRadius; y++)
//				{
//					float4 color = tex2D(_MainTex, uv + float2(x * spaceX, y * spaceY));
//					colorTmp += color;
//				}
//			}
//			return colorTmp / count;
//		}
//
//		//计算权重
//		float GetGaussianDistribution(float x, float y, float rho) {
//			float g = 1.0f / sqrt(2.0f * 3.141592654f * rho * rho);
//			return g * exp(-(x * x + y * y) / (2 * rho * rho));
//		}
//
//		float4 GetGaussBlurColor(float2 uv)
//		{
//			//算出一个像素的空间
//			float spaceX = 1.0 / _TextureSizeX; //算出一个像素的空间
//			float spaceY = 1.0 / _TextureSizeY; //算出一个像素的空间
//
//			//参考正态分布曲线图，可以知道 3σ 距离以外的点，权重已经微不足道了。
//			//反推即可知道当模糊半径为r时，取σ为 r/3 是一个比较合适的取值。
//			float rho = (float)_BlurRadius * spaceX / 3.0;
//
//			//---权重总和
//			float weightTotal = 0;
//			for (int x = -_BlurRadius; x <= _BlurRadius; x++)
//			{
//				for (int y = -_BlurRadius; y <= _BlurRadius; y++)
//				{
//					weightTotal += GetGaussianDistribution(x * spaceX, y * spaceY, rho);
//				}
//			}
//			//--------
//			float4 colorTmp = float4(0, 0, 0, 0);
//			for (int x = -_BlurRadius; x <= _BlurRadius; x++)
//			{
//				for (int y = -_BlurRadius; y <= _BlurRadius; y++)
//				{
//					float weight = GetGaussianDistribution(x * spaceX, y * spaceY, rho) / weightTotal;
//
//					float4 color = tex2D(_MainTex, uv + float2(x * spaceX, y * spaceY));
//					color = color * weight;
//					colorTmp += color;
//				}
//			}
//			colorTmp.rgb *= _Black;
//			return colorTmp;
//		}
//
//		v2f_withBlurCoordsSGX vertBlurHorizontalSGX(appdata_img v)
//		{
//			v2f_withBlurCoordsSGX o;
//			o.pos = UnityObjectToClipPos(v.vertex);
//
//			o.uv = v.texcoord.xy;
//
//			/*half2 netFilterWidth = _MainTex_TexelSize.xy * half2(1.0, 0.0) * _blurSize;
//			half4 coords = -netFilterWidth.xyxy * 3.0;
//
//			o.offs[0] = v.texcoord.xyxy + coords * coordOffs;
//			coords += netFilterWidth.xyxy;
//			o.offs[1] = v.texcoord.xyxy + coords * coordOffs;
//			coords += netFilterWidth.xyxy;
//			o.offs[2] = v.texcoord.xyxy + coords * coordOffs;*/
//
//			return o;
//		}
//
//		v2f_withBlurCoordsSGX vertBlurVerticalSGX(appdata_img v)
//		{
//			v2f_withBlurCoordsSGX o;
//			o.pos = UnityObjectToClipPos(v.vertex);
//
//			o.uv = v.texcoord.xy;
// 
//			/*half2 netFilterWidth = _MainTex_TexelSize.xy * half2(0.0, 1.0) * _blurSize;
//			half4 coords = -netFilterWidth.xyxy * 3.0;
//
//			o.offs[0] = v.texcoord.xyxy + coords * coordOffs;
//			coords += netFilterWidth.xyxy;
//			o.offs[1] = v.texcoord.xyxy + coords * coordOffs;
//			coords += netFilterWidth.xyxy;
//			o.offs[2] = v.texcoord.xyxy + coords * coordOffs;*/
//
//			return o;
//		}
//
//		half4 fragBlurSGX(v2f_withBlurCoordsSGX i) : COLOR
//		{
//			/*half2 uv = i.uv;
//
//			half4 color = tex2D(_MainTex, i.uv) * curve[3];
//
//			for (int l = 0; l < 3; l++)
//			{
//				half4 tapA = tex2D(_MainTex, i.offs[l].xy);
//				half4 tapB = tex2D(_MainTex, i.offs[l].zw);
//				color += (tapA + tapB) * curve[l];
//			}
//			return color;
//			*/
//
//			return GetGaussBlurColor(i.uv);
//		}
//
//		ENDCG
//
//		SubShader {
// 
//		LOD 100
//
//		Tags
//		{
//			"Queue" = "Transparent"
//			"IgnoreProjector" = "True"
//			"RenderType" = "Transparent"
//			"PreviewType" = "Plane"
//		}
//
//		Stencil
//		{
//			Ref[_Stencil]
//			Comp[_StencilComp]
//			Pass[_StencilOp]
//			ReadMask[_StencilReadMask]
//			WriteMask[_StencilWriteMask]
//		}
//
//		Cull Off
//		Lighting Off
//		ZWrite Off
//		Blend SrcAlpha OneMinusSrcAlpha
//		ColorMask[_ColorMask]
//
//
//		Pass{
//			//ZTest Always
//
//			CGPROGRAM
//
//#pragma vertex vertBlurHorizontalSGX 
//#pragma fragment fragBlurSGX 
//
//			ENDCG
//		}
//
//
//		/*Pass{
//			//ZTest Always
//
//			CGPROGRAM
//
//#pragma vertex vertBlurVerticalSGX  
//#pragma fragment fragBlurSGX  
//
//			ENDCG
//		}*/
//	}
//
//	FallBack Off
//}