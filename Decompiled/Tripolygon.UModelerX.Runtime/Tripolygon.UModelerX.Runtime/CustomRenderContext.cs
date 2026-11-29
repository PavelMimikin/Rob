using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public class CustomRenderContext : IDisposable
{
	private static GameObject _cachedCameraObj;

	private static Camera _cachedCamera;

	private Camera renderCamera;

	private GameObject renderObject;

	private RenderTexture backupRenderTexture;

	private RenderTexture renderTexture;

	private int renderWidth;

	private int renderHeight;

	private bool temporaryRenderTexture;

	private static CustomRenderContext current;

	public static IRenderTextureRenderer externalRenderer;

	internal RenderTexture RenderTexture => null;

	internal Camera RenderCamera => null;

	public int RenderWidth => 0;

	public int RenderHeight => 0;

	public static CustomRenderContext Current => null;

	void IDisposable.Dispose()
	{
	}

	public RenderTexture SetTemporaryRenderTexture(RenderTextureFormat renderTextureFormat)
	{
		return null;
	}

	public RenderTexture SetRenderTexture(RenderTextureFormat renderTextureFormat, RenderTexture renderTexture)
	{
		return null;
	}

	public void SetCamera(Camera camera)
	{
	}

	public void RenderMesh(Mesh mesh, Transform transform, Material material, Shader shader, string shaderTag, RenderTexture renderTexture)
	{
	}

	public void RenderTextureEnd()
	{
	}
}
