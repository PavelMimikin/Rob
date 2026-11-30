using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.VendorTree
{
	[BinarySerializable]
	public class VendorTreeConfig
	{
		[CompilerGenerated]
		private readonly ExpiringResourceDescription _003CGetLockedNodesPriceItemsCountExpiringResource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAlwaysCountedPriceItemThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBlockedUnderRaid_003Ek__BackingField;

		public ExpiringResourceDescription GetLockedNodesPriceItemsCountExpiringResource
		{
			[CompilerGenerated]
			get
			{
				return _003CGetLockedNodesPriceItemsCountExpiringResource_003Ek__BackingField;
			}
		}

		public float AlwaysCountedPriceItemThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CAlwaysCountedPriceItemThreshold_003Ek__BackingField;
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

		public VendorTreeConfig(ExpiringResourceDescription getLockedNodesPriceItemsCountExpiringResource, float alwaysCountedPriceItemThreshold, bool isBlockedUnderRaid)
		{
		}
	}
}
