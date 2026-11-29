using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.Universal;

[Obsolete("Deprecated in favor of RTHandle. #from(2022.1) #breakingFrom(2023.1)", true)]
public struct RenderTargetHandle
{
	public static readonly RenderTargetHandle CameraTarget;

	public int id { get; set; } = 0;

	private RenderTargetIdentifier rtid
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public RenderTargetHandle(RenderTargetIdentifier renderTargetIdentifier)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		rtid = default;
	}

	public RenderTargetHandle(RTHandle rtHandle)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		rtid = default;
	}

	internal static RenderTargetHandle GetCameraTarget(ref CameraData cameraData)
	{
		return default;
	}

	public void Init(string shaderProperty)
	{
	}

	public void Init(RenderTargetIdentifier renderTargetIdentifier)
	{
	}

	public RenderTargetIdentifier Identifier()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public bool HasInternalRenderTargetId()
	{
		return false;
	}

	public bool Equals(RenderTargetHandle other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(RenderTargetHandle c1, RenderTargetHandle c2)
	{
		return false;
	}

	public static bool operator !=(RenderTargetHandle c1, RenderTargetHandle c2)
	{
		return false;
	}
}
