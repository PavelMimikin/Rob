using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.Collections;

namespace Game.Battle.Entities.Player.Models
{
	public class PopupDamageModel
	{
		private const int _maxPopups = 32;

		private readonly Stack<int> _addedPopups;

		private readonly List<int> _removedPopups;

		private readonly Queue<int> _activePopups;

		private readonly Stack<int> _freePopups;

		private readonly PopupData[] _popups;

		[CompilerGenerated]
		private readonly StackEnumeratorNonAlloc<int> _003CAdded_003Ek__BackingField;

		public int RemovedCount
		{
			get
			{
				return 0;
			}
		}

		public StackEnumeratorNonAlloc<int> Added
		{
			[CompilerGenerated]
			get
			{
				return _003CAdded_003Ek__BackingField;
			}
		}

		public void RemoveFirstActive()
		{
		}

		public bool TryAdd(out int index)
		{
			index = default(int);
			return false;
		}

		public void MoveAddedToActive()
		{
		}

		public bool TryGetFirstActive(out int index)
		{
			index = default(int);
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
}
