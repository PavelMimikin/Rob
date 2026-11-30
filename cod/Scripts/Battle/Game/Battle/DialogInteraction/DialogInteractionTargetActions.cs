using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.DialogInteraction
{
	public class DialogInteractionTargetActions
	{
		private readonly DialogInteractionView _view;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly DialogInteractionSoundModel _soundModel;

		[CompilerGenerated]
		private readonly TargetAction _003CInteractAction_003Ek__BackingField;

		public TargetAction InteractAction
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractAction_003Ek__BackingField;
			}
		}

		public DialogInteractionTargetActions(PersonalNotificationModel personalNotificationModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent, DialogInteractionView view, DialogInteractionSoundModel soundModel)
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void OnShowDescription()
		{
		}
	}
}
