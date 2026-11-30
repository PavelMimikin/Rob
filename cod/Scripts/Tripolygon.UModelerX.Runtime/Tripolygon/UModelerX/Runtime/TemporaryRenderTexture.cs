using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class TemporaryRenderTexture : IDisposable
	{
		private RenderTexture renderTexture;

		public RenderTexture RenderTexture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TemporaryRenderTexture(RenderTexture sourceTexture)
		{
		}

		public TemporaryRenderTexture(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite = (RenderTextureReadWrite)2)
		{
		}

		public void Dispose()
		{
		}
	}
}
