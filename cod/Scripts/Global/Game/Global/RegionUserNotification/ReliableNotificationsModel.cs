using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References;

namespace Game.Global.RegionUserNotification
{
	public class ReliableNotificationsModel
	{
		[CompilerGenerated]
		private readonly IReadOnlyCollection<ReliableNotificationDescription> _003CReliableNotifications_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool[] _003CShownNotifications_003Ek__BackingField;

		public IReadOnlyCollection<ReliableNotificationDescription> ReliableNotifications
		{
			[CompilerGenerated]
			get
			{
				return _003CReliableNotifications_003Ek__BackingField;
			}
		}

		public bool ReliableNotificationsInitialized { get; set; }

		public bool[] ShownNotifications
		{
			[CompilerGenerated]
			get
			{
				return _003CShownNotifications_003Ek__BackingField;
			}
		}

		public bool HasShownNotifications { get; set; }

		public ReliableNotificationsModel(IReadOnlyCollection<ReliableNotificationDescription> collection)
		{
		}
	}
}
