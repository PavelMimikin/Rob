using Game.Battle.Achievement;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Plot.PlanningBoard;

public class PlanningBoardTargetActions : IPlotInteractiveActions
{
	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly AchievementsDialogModel _dialogModel;

	private readonly LocationPlanningBoardView _locationPlanningBoardView;

	public TargetAction UseAction { get; }

	public PlanningBoardTargetActions(PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, AchievementsDialogModel dialogModel, LocationPlanningBoardView locationPlanningBoardView)
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void Use()
	{
	}
}
