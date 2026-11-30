using System;
using UnityEngine.Localization;

namespace Game.Targets
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public interface ITargetActionItem
	{
		Action Action { get; }

		LocalizedString Hint { get; }

		string Pictogram { get; }

		bool IsHintActive { get; }
	}
}
