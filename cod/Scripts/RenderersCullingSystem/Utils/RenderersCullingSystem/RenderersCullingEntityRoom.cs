using System;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	[Serializable]
	public class RenderersCullingEntityRoom
	{
		[field: SerializeField]
		public int EntityId { get; private set; }

		[field: SerializeField]
		public int RoomId { get; private set; }

		public RenderersCullingEntityRoom(int entityId, int roomId)
		{
		}
	}
}
