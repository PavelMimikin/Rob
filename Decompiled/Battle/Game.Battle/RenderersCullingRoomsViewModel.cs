using System.Collections.Generic;
using Framework.Core.Collections;
using UnityEngine;
using Utils.RenderersCullingSystem;

namespace Game.Battle;

public class RenderersCullingRoomsViewModel
{
	private readonly Dictionary<Transform, ReadOnly.Dictionary<int, RenderersCullingRoomModel>> _roomsByRoot;

	private readonly List<RenderersCullingRoomModel> _addedRooms;

	private readonly List<RenderersCullingRoomModel> _removedRooms;

	public IReadOnlyList<RenderersCullingRoomModel> AddedRooms => null;

	public IReadOnlyList<RenderersCullingRoomModel> RemovedRooms => null;

	public ReadOnly.Dictionary<Transform, ReadOnly.Dictionary<int, RenderersCullingRoomModel>> RoomsByRoot { get; }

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
