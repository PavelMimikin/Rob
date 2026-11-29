using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public abstract class IDRenderer
{
	protected Matrix4x4 localToWorldMatrix;

	protected Mesh idRenderMesh;

	protected RenderTexture renderCaptureTexture;

	protected EdBuildVersion buildVersion;

	protected Vector3 position;

	protected Quaternion rotation;

	protected float fieldOfView;

	protected bool orthographic;

	protected float nearClipPlane;

	protected float farClipPlane;

	protected float orthographicSize;

	protected bool backfaceSelect;

	protected int renderWidth;

	protected int renderHeight;

	private static RenderTextureFormat[] IDRenderFormats;

	private static RenderTextureFormat idRenderFormat;

	protected static Texture2D readIDTexture1x1;

	internal RenderTexture RenderTextureCapture => null;

	internal bool supportRender => false;

	internal bool BackfaceSelect => false;

	private static RenderTextureFormat IDRenderFormat => (RenderTextureFormat)0;

	protected abstract Shader IDShader { get; }

	protected abstract Material EditorMaterialId { get; }

	protected bool CheckRefreshRender(Camera cameraSceneView, Mesh mesh, Transform transform, EdBuildVersion buildVersion, bool backfaceSelect)
	{
		return false;
	}

	protected void RenderID(Camera cameraSceneView, Mesh mesh, Transform transform, EdBuildVersion buildVersion, bool backfaceSelect)
	{
	}

	protected int[] GetIDs(Rect captureRect)
	{
		return null;
	}

	protected int[] GetIDs(Vector2 pos, float radius)
	{
		return null;
	}

	protected int[] GetIDs(Vector2Int pos0, Vector2Int pos1, int radius)
	{
		return null;
	}
}
