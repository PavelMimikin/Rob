using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.CustomizationInteraction
{
	public class CustomizationInteractionTargetActions : IPlotInteractiveActions
	{
		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CustomizationInteractionView _view;

		[CompilerGenerated]
		private readonly TargetAction _003CUseAction_003Ek__BackingField;

		public TargetAction UseAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUseAction_003Ek__BackingField;
			}
		}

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
}
