using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Tripolygon.UModelerX.Runtime
{
	public class RenderTextureCustomShader : IDisposable
	{
		internal Camera RenderCamera
		{
			get
			{
				return null;
			}
		}

		internal RenderTexture RenderTexture
		{
			get
			{
				return null;
			}
		}

		private static GraphicsFormat GetRenderTextureToGraphicsFormat(RenderTextureFormat format)
		{
			return (GraphicsFormat)0;
		}

		public static RenderTextureFormat GetSupportRenderTextureFormat(RenderTextureFormat[] formatLists)
		{
			return (RenderTextureFormat)0;
		}

		public static TextureFormat GetSupportTextureFormat(TextureFormat[] formatLists)
		{
			return (TextureFormat)0;
		}

		public RenderTextureCustomShader(Camera camera, Mesh mesh, Transform transform, Material material, Shader shader, string shaderTag, RenderTexture renderCaptureTexture, RenderTextureFormat renderTextureFormat, int cullMode)
		{
		}

		public RenderTextureCustomShader(Camera camera, Mesh mesh, Transform transform, Material material, Shader shader, string shaderTag, RenderTexture renderTexture)
		{
		}

		void IDisposable.Dispose()
		{
		}
	}
}
