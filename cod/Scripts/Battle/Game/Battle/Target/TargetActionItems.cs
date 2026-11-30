using System;
using System.Collections;
using System.Collections.Generic;
using Game.Targets;

namespace Game.Battle.Target
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public class TargetActionItems : ITargetActionItems, IReadOnlyList<ITargetActionItem>, IEnumerable<ITargetActionItem>, IEnumerable, IReadOnlyCollection<ITargetActionItem>
	{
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

		public TargetActionItems(List<ITargetActionItem> items)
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
