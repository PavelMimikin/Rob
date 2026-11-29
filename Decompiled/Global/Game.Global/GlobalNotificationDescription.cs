using System.Collections.Generic;
using UnityEngine;

namespace Game.Global;

public class GlobalNotificationDescription : ScriptableObject, ISerializationCallbackReceiver
{
	public enum NotificationType
	{
		Default,
		Bet,
		CloseRoom,
		ClanBattle,
		SkinCenterUnlock,
		Debt,
		NewRealm,
		VendorTree
	}

	[SerializeField]
	private List<GlobalNotificationViewDescription> _notifications;

	private readonly Dictionary<NotificationType, GlobalNotificationViewDescription> _notificationsDictionary;

	public IReadOnlyDictionary<NotificationType, GlobalNotificationViewDescription> Notifications => null;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
