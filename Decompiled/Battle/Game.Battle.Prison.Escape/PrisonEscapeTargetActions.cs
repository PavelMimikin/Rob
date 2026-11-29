using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Prison.Escape;

public class PrisonEscapeTargetActions
{
	private readonly GlobalModel _globalModel;

	private readonly BattleModel _battleModel;

	public TargetAction Open { get; }

	public PrisonEscapeTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
	{
	}

	private void OpenDialogAction()
	{
	}

	private void OpenRealmsList()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id)
	{
	}
}
