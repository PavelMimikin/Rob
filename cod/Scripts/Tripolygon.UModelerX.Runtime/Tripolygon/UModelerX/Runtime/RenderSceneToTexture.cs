using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class RenderSceneToTexture : IDisposable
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

		public static RenderTextureFormat GetSupportRenderTextureFormat(RenderTextureFormat[] formatLists)
		{
			return (RenderTextureFormat)0;
		}

		public static TextureFormat GetSupportTextureFormat(TextureFormat[] formatLists)
		{
			return (TextureFormat)0;
		}

		void IDisposable.Dispose()
		{
		}
	}
}
