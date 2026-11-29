using System;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class WrapperTargetActionItem : ITargetActionItem
{
	private readonly TargetAction _targetAction;

	public Action Action => null;

	public LocalizedString Hint => null;

	public string Pictogram => null;

	public bool IsHintActive => false;

	public WrapperTargetActionItem(TargetAction targetAction)
	{
	}
}
