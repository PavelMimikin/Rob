using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Prison
{
	public class PrisonEnterTypeDescription : EnumItem
	{
		private static readonly Enum<PrisonEnterTypeDescription> _enum;

		[CompilerGenerated]
		private readonly int _003CYears_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PrisonEnterTypeDescription _003CBeforeRealmLifetimeEnded_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PrisonEnterTypeDescription _003CAfterRealmLifetimeEnded_003Ek__BackingField;

		public static ReadOnlyEnum<PrisonEnterTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public int Years
		{
			[CompilerGenerated]
			get
			{
				return _003CYears_003Ek__BackingField;
			}
		}

		public static PrisonEnterTypeDescription BeforeRealmLifetimeEnded
		{
			[CompilerGenerated]
			get
			{
				return _003CBeforeRealmLifetimeEnded_003Ek__BackingField;
			}
		}

		public static PrisonEnterTypeDescription AfterRealmLifetimeEnded
		{
			[CompilerGenerated]
			get
			{
				return _003CAfterRealmLifetimeEnded_003Ek__BackingField;
			}
		}

		private PrisonEnterTypeDescription(string id, int years)
			: base(null, 0)
		{
		}
	}
}
