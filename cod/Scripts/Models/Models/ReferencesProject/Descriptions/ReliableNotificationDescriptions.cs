using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References;

namespace Models.ReferencesProject.Descriptions
{
	public static class ReliableNotificationDescriptions
	{
		private static readonly Enum<ReliableNotificationDescription> _enum;

		[CompilerGenerated]
		private static readonly ReliableNotificationDescription _003CEvicted_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ReliableNotificationDescription _003CClanJoined_003Ek__BackingField;

		public static ReadOnlyEnum<ReliableNotificationDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ReliableNotificationDescription Evicted
		{
			[CompilerGenerated]
			get
			{
				return _003CEvicted_003Ek__BackingField;
			}
		}

		public static ReliableNotificationDescription ClanJoined
		{
			[CompilerGenerated]
			get
			{
				return _003CClanJoined_003Ek__BackingField;
			}
		}

		private static ReliableNotificationDescription New(string id, bool isRealmScoped)
		{
			return null;
		}
	}
}
