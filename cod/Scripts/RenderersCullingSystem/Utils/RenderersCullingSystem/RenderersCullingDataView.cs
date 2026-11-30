using System.Collections.Generic;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	public class RenderersCullingDataView : MonoBehaviour
	{
		[field: SerializeField]
		public List<Renderer> Renderers { get; private set; }

		[field: SerializeField]
		public List<Renderer> HidingObjectRenderers { get; private set; }

		[field: SerializeField]
		public List<RenderersCullingRoomVolume> RoomVolumes { get; private set; }

		[field: SerializeField]
		public List<RenderersCullingRoomPart> RoomParts { get; private set; }

		[field: SerializeField]
		public List<RenderersCullingEntityRoom> EntityRooms { get; private set; }
	}
}
