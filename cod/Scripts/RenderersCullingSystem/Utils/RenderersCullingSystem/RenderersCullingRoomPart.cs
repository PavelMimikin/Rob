using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	[Serializable]
	public class RenderersCullingRoomPart
	{
		[field: SerializeField]
		public int RoomId { get; private set; }

		[field: SerializeField]
		public List<AkRoomPortal> Portals { get; private set; }

		[field: SerializeField]
		public List<Renderer> Renderers { get; private set; }

		public RenderersCullingRoomPart(int roomId, List<AkRoomPortal> portals, List<Renderer> renderers)
		{
		}
	}
}
