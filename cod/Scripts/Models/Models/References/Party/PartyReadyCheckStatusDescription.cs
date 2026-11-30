using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Party
{
	public class PartyReadyCheckStatusDescription : EnumItem
	{
		private static readonly Enum<PartyReadyCheckStatusDescription> _enum;

		[CompilerGenerated]
		private static readonly PartyReadyCheckStatusDescription _003CReady_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PartyReadyCheckStatusDescription _003CNotReady_003Ek__BackingField;

		public static ReadOnlyEnum<PartyReadyCheckStatusDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PartyReadyCheckStatusDescription Ready
		{
			[CompilerGenerated]
			get
			{
				return _003CReady_003Ek__BackingField;
			}
		}

		public static PartyReadyCheckStatusDescription NotReady
		{
			[CompilerGenerated]
			get
			{
				return _003CNotReady_003Ek__BackingField;
			}
		}

		private PartyReadyCheckStatusDescription(string id)
			: base(null, 0)
		{
		}
	}
}
