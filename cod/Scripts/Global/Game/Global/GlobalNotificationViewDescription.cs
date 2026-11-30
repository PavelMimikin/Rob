using System;
using UnityEngine;

namespace Game.Global
{
	[Serializable]
	public class GlobalNotificationViewDescription
	{
		[field: SerializeField]
		public GlobalNotificationDescription.NotificationType NotificationType { get; private set; }

		[field: SerializeField]
		public Sprite Sprite { get; private set; }
	}
}
