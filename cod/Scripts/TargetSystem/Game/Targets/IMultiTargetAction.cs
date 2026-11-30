using System;

namespace Game.Targets
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public interface IMultiTargetAction : ITargetAction
	{
		ITargetActionItems Items { get; }
	}
}
