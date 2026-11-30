using System;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	[Serializable]
	public class RenderersCullingRoomVolume
	{
		[field: SerializeField]
		public int Id { get; private set; }

		[field: SerializeField]
		public Matrix4x4 CameraVolumeWorldToLocal { get; private set; }

		[field: SerializeField]
		public Bounds CameraVolumeLocalBounds { get; private set; }

		public RenderersCullingRoomVolume(int id, Matrix4x4 cameraVolumeWorldToLocal, Bounds cameraVolumeLocalBounds)
		{
		}
	}
}
