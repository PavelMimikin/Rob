using System.Collections.Generic;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	public class RoomsRenderersCuller
	{
		private class RoomState
		{
			public readonly RenderersCullingRoomModel Model;

			public readonly int[] VisibilityIndices;

			public RoomState(RenderersCullingRoomModel model, int[] visibilityIndices)
			{
			}
		}

		private readonly RenderersVisibility _visibility;

		private readonly List<RoomState> _rooms;

		public RoomsRenderersCuller(RenderersVisibility visibility)
		{
		}

		public void Add(RenderersCullingRoomModel roomModel)
		{
		}

		public void Remove(RenderersCullingRoomModel roomModel)
		{
		}

		public void Update(Vector3 cameraPosition)
		{
		}

		private void SetCulled(RoomState state, bool isCulled)
		{
		}

		private static bool IsInsideCameraVolume(RenderersCullingRoom room, Vector3 position)
		{
			return false;
		}

		private static bool IsClosed(RenderersCullingRoom room)
		{
			return false;
		}
	}
}
