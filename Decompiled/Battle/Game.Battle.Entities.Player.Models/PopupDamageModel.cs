using System.Collections.Generic;
using Models.Utils.Collections;

namespace Game.Battle.Entities.Player.Models;

public class PopupDamageModel
{
	private const int _maxPopups = 32;

	private readonly Stack<int> _addedPopups;

	private readonly List<int> _removedPopups;

	private readonly Queue<int> _activePopups;

	private readonly Stack<int> _freePopups;

	private readonly PopupData[] _popups;

	public int RemovedCount => 0;

	public StackEnumeratorNonAlloc<int> Added { get; }

	public void RemoveFirstActive()
	{
	}

	public bool TryAdd(out int index)
	{
		index = default;
		return false;
	}

	public void MoveAddedToActive()
	{
	}

	public bool TryGetFirstActive(out int index)
	{
		index = default;
		return false;
	}

	public ref PopupData Get(int index)
	{
		throw null;
	}

	public int GetRemovedFromIndex(int index)
	{
		return 0;
	}

	public void Clear()
	{
	}
}
