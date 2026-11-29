using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils.RenderersCullingSystem;

[Serializable]
public class RenderersCullingRoom
{
	public const int NoRoomId = -1;

	[field: SerializeField]
	public int Id { get; private set; }

	[field: SerializeField]
	public Matrix4x4 CameraVolumeWorldToLocal
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Bounds CameraVolumeLocalBounds
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public List<AkRoomPortal> Portals { get; private set; }

	[field: SerializeField]
	public List<Renderer> Renderers { get; private set; }

	public RenderersCullingRoom(int id, Matrix4x4 cameraVolumeWorldToLocal, Bounds cameraVolumeLocalBounds, List<AkRoomPortal> portals, List<Renderer> renderers)
	{
	}

	public RenderersCullingRoom Rebase(Matrix4x4 newSpaceToCurrentSpace)
	{
		return null;
	}
}
