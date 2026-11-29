using System;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

[Obsolete("Используйте TargetAction. Класс является устаревшей реализацией экшена")]
public class AvailableTargetAction : ITargetAction
{
	public readonly LocalizedString Tip;

	public Action Action { get; }

	public int Priority { get; set; }

	public string Pictogram { get; private set; }

	public AvailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, string pictogram)
	{
	}

	public AvailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority)
	{
	}
}
