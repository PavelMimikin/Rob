using Game.Battle.EntityModel.Plot;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.CustomizationInteraction;

public class CustomizationInteractionTargetActions : IPlotInteractiveActions
{
	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly SkinCenterDialogModel _skinCenterDialogModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly CustomizationInteractionView _view;

	public TargetAction UseAction { get; }

	public CustomizationInteractionTargetActions(GlobalModel globalModel, BattleModel battleModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, CustomizationInteractionView view)
	{
	}

	private void Use()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
