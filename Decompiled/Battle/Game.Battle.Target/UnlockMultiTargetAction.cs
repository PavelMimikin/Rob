using System;
using Game.Global.Notification;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class UnlockMultiTargetAction : IMultiTargetAction, ITargetAction
{
	private readonly int _validPriority;

	private readonly int _invalidPriority;

	private readonly Action<LocalizedString, PersonalNotificationActionIds> _invalidAction;

	private readonly TargetModel _targetModel;

	public LocalizedString InvalidDescription { get; }

	public int Priority { get; set; }

	public bool IsValid { get; private set; }

	public ITargetActionItems Items { get; }

	public LocalizedString InvalidNotification { get; private set; }

	public Action Action => null;

	public UnlockMultiTargetAction(TargetActionPriority validPriority, TargetActionPriority invalidPriority, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, LocalizedString invalidDescription, TargetModel targetModel, UnlockTargetActionItems unlockTargetActionItems)
	{
	}

	public void Valid()
	{
	}

	public void Invalid(LocalizedString invalidNotification)
	{
	}
}
