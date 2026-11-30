using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Mail.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Mailbox
{
	public class MailboxTargetActions
	{
		private readonly GlobalModel _globalModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly MailDialogModel _mailDialogModel;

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

		public MailboxTargetActions(GlobalModel globalModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription)
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void Use()
		{
		}
	}
}
