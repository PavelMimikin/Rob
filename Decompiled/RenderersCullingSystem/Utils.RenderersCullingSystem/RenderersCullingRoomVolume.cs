using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils.RenderersCullingSystem;

[Serializable]
public class RenderersCullingRoomVolume
{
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

	public RenderersCullingRoomVolume(int id, Matrix4x4 cameraVolumeWorldToLocal, Bounds cameraVolumeLocalBounds)
	{
	}
}
