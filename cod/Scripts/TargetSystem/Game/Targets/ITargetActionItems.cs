using System;
using System.Collections;
using System.Collections.Generic;

namespace Game.Targets
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public interface ITargetActionItems : IReadOnlyList<ITargetActionItem>, IEnumerable<ITargetActionItem>, IEnumerable, IReadOnlyCollection<ITargetActionItem>
	{
		[Obsolete]
		void Resort();
	}
}
