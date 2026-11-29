using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.WindowBlinds;

public class WindowBlindsTargetActions
{
	private readonly BattleInputModel _battleInputModel;

	private readonly WindowBlindsEntityModel _entityModel;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	public TargetAction Open { get; }

	public TargetAction Close { get; }

	public WindowBlindsTargetActions(GlobalModel globalModel, BattleModel battleModel, WindowBlindsEntityModel entityModel, BattleScreenContent battleScreenContent)
	{
	}

	private void OpenBlinds()
	{
	}

	private void CloseBlinds()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
