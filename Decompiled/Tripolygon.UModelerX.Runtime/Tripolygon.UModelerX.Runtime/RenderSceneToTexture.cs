using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public class RenderSceneToTexture : IDisposable
{
	internal Camera RenderCamera => null;

	internal RenderTexture RenderTexture => null;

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
