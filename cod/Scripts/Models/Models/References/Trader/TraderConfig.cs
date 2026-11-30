using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Trader
{
	[BinarySerializable]
	public class TraderConfig
	{
		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CGetCashItemCountExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBlockedUnderRaid_003Ek__BackingField;

		public ExpiringResourceDescription GetCashItemCountExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CGetCashItemCountExpiringResource_003Ek__BackingField;
			}
		}

		public bool IsBlockedUnderRaid
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBlockedUnderRaid_003Ek__BackingField;
			}
		}

		public TraderConfig(ExpiringResourceDescription getCashItemCountExpiringResource, bool isBlockedUnderRaid)
		{
		}
	}
}
