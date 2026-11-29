using System;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class AvailableTargetActionItem : ITargetActionItem
{
	public LocalizedString Hint { get; }

	public Action Action { get; }

	public string Pictogram { get; set; }

	public bool IsHintActive => false;

	public AvailableTargetActionItem(LocalizedString hint, Action action, string pictogram = "")
	{
	}
}
