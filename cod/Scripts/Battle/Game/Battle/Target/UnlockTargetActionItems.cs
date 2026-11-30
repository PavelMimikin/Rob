using System;
using System.Collections;
using System.Collections.Generic;
using Game.Targets;

namespace Game.Battle.Target
{
	[Obsolete("Использовать логику вариантов, вместо этого класса. См примеры в LootNodesTargetActions & BuilderDoorWithBlindsTargetActions")]
	public class UnlockTargetActionItems : ITargetActionItems, IReadOnlyList<ITargetActionItem>, IEnumerable<ITargetActionItem>, IEnumerable, IReadOnlyCollection<ITargetActionItem>
	{
		private readonly Func<bool> _alarmEnabled;

		private readonly ITargetActionItem _unlock;

		private readonly ITargetActionItem _unlockWithLockpick;

		private readonly List<ITargetActionItem> _items;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ITargetActionItem this[int index]
		{
			get
			{
				return null;
			}
		}

		public UnlockTargetActionItems(Func<bool> alarmEnabled, ITargetActionItem unlock, ITargetActionItem unlockWithLockpick)
		{
		}

		public void Resort()
		{
		}

		public IEnumerator<ITargetActionItem> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
