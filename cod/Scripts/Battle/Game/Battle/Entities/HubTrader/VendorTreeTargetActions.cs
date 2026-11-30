using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Battle.VendorTree.Models;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Entities.HubTrader
{
	public class VendorTreeTargetActions
	{
		private readonly GlobalModel _globalModel;

		private readonly VendorTreeDialogModel _vendorTreeDialogModel;

		[CompilerGenerated]
		private readonly TargetAction _003COpenAction_003Ek__BackingField;

		public TargetAction OpenAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenAction_003Ek__BackingField;
			}
		}

		public VendorTreeTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
		{
		}

		private void Open()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
