using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	[Serializable]
	public class RenderersCullingRoom
	{
		public const int NoRoomId = -1;

		[field: SerializeField]
		public int Id { get; private set; }

		[field: SerializeField]
		public Matrix4x4 CameraVolumeWorldToLocal { get; private set; }

		[field: SerializeField]
		public Bounds CameraVolumeLocalBounds { get; private set; }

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
}
