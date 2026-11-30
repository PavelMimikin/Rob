using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using UnityEngine;
using Utils.RenderersCullingSystem;

namespace Game.Battle
{
	public class RenderersCullingRoomsViewModel
	{
		private readonly Dictionary<Transform, ReadOnly.Dictionary<int, RenderersCullingRoomModel>> _roomsByRoot;

		private readonly List<RenderersCullingRoomModel> _addedRooms;

		private readonly List<RenderersCullingRoomModel> _removedRooms;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<Transform, ReadOnly.Dictionary<int, RenderersCullingRoomModel>> _003CRoomsByRoot_003Ek__BackingField;

		public IReadOnlyList<RenderersCullingRoomModel> AddedRooms
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<RenderersCullingRoomModel> RemovedRooms
		{
			get
			{
				return null;
			}
		}

		public ReadOnly.Dictionary<Transform, ReadOnly.Dictionary<int, RenderersCullingRoomModel>> RoomsByRoot
		{
			[CompilerGenerated]
			get
			{
				return _003CRoomsByRoot_003Ek__BackingField;
			}
		}

		public void AddRooms(Transform root, List<RenderersCullingRoom> rooms)
		{
		}

		public void RemoveRooms(Transform root)
		{
		}

		public void ClearChanges()
		{
		}
	}
}
