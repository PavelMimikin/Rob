using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Prison;

namespace Models.References
{
	public class LeaveRealmReasonDescription : EnumItem
	{
		private static readonly Enum<LeaveRealmReasonDescription> _enum;

		[CompilerGenerated]
		private readonly PrisonEnterTypeDescription _003CPrisonEnterType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBeforeRealmLifetimeEnded_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LeaveRealmReasonDescription _003CBeforeRealmLifetimeEnded_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LeaveRealmReasonDescription _003CAfterRealmLifetimeEnded_003Ek__BackingField;

		public static ReadOnlyEnum<LeaveRealmReasonDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public PrisonEnterTypeDescription PrisonEnterType
		{
			[CompilerGenerated]
			get
			{
				return _003CPrisonEnterType_003Ek__BackingField;
			}
		}

		public bool IsBeforeRealmLifetimeEnded
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBeforeRealmLifetimeEnded_003Ek__BackingField;
			}
		}

		public static LeaveRealmReasonDescription BeforeRealmLifetimeEnded
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforeRealmLifetimeEnded_003Ek__BackingField;
			}
		}

		public static LeaveRealmReasonDescription AfterRealmLifetimeEnded
		{
			[CompilerGenerated]
			get
			{
				return _003CAfterRealmLifetimeEnded_003Ek__BackingField;
			}
		}

		private LeaveRealmReasonDescription(string id, PrisonEnterTypeDescription prisonEnterType, bool isBeforeRealmLifetimeEnded)
			: base(null, 0)
		{
		}
	}
}
