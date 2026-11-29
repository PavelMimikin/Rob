using System;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

[Obsolete("Используйте TargetAction. Класс является устаревшей реализацией экшена")]
public class UnavailableTargetAction : ITargetAction
{
	public LocalizedString Tip { get; }

	public Action Action { get; }

	public int Priority { get; set; }

	public LocalizedString InvalidDescription { get; }

	public string Pictogram { get; set; }

	public UnavailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, LocalizedString invalidDescription, string pictogram)
	{
	}

	public UnavailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, LocalizedString invalidDescription)
	{
	}
}
