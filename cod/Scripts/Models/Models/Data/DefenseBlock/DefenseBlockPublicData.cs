using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.DefenseBlock
{
	public class DefenseBlockPublicData : CompositeData
	{
		[CompilerGenerated]
		private readonly TimestampData _003CRaidLockTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CIsRaided_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CIsSlotsEmpty_003Ek__BackingField;

		public TimestampData RaidLockTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidLockTs_003Ek__BackingField;
			}
		}

		public BoolData IsRaided
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRaided_003Ek__BackingField;
			}
		}

		public BoolData IsSlotsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSlotsEmpty_003Ek__BackingField;
			}
		}

		public DefenseBlockPublicData()
		{
		}

		public DefenseBlockPublicData(TimestampData raidLockTs, BoolData isRaided)
		{
		}
	}
}
