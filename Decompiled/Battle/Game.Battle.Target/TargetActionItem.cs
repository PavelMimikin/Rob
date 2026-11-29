using System;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class TargetActionItem : ITargetActionItem
{
	private readonly Action _validAction;

	private readonly Action _invalidAction;

	private readonly Func<bool> _isValid;

	public Action Action => null;

	public LocalizedString Hint { get; }

	public string Pictogram { get; set; }

	public bool IsHintActive => false;

	public TargetActionItem(LocalizedString hint, Action validAction, Action invalidAction, Func<bool> isValid)
	{
	}

	public TargetActionItem(LocalizedString hint, string pictogram, Action validAction, Action invalidAction, Func<bool> isValid)
	{
	}
}
