using System.Collections.Generic;
using UnityEngine;

namespace Game.Global
{
	public class GlobalNotificationDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		public enum NotificationType
		{
			Default = 0,
			Bet = 1,
			CloseRoom = 2,
			ClanBattle = 3,
			SkinCenterUnlock = 4,
			Debt = 5,
			NewRealm = 6,
			VendorTree = 7
		}

		[SerializeField]
		private List<GlobalNotificationViewDescription> _notifications;

		private readonly Dictionary<NotificationType, GlobalNotificationViewDescription> _notificationsDictionary;

		public IReadOnlyDictionary<NotificationType, GlobalNotificationViewDescription> Notifications
		{
			get
			{
				return null;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
