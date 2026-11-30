using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.DefenseBlock
{
	public class DefenseBlockDatabaseData : CompositeData
	{
		[CompilerGenerated]
		private readonly DefenseBlockDefenseModuleSlotsData _003CDefenseModuleSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockSpecialModuleSlotsData _003CSpecialModuleSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimestampData _003CRaidLockTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CIsRaided_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StringData _003CRaidId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoolData _003CNeedSendRaidLockEndAnalytics_003Ek__BackingField;

		public DefenseBlockDefenseModuleSlotsData DefenseModuleSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseModuleSlots_003Ek__BackingField;
			}
		}

		public DefenseBlockSpecialModuleSlotsData SpecialModuleSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecialModuleSlots_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> DefensePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CDefensePoints_003Ek__BackingField;
			}
		}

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

		public StringData RaidId
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidId_003Ek__BackingField;
			}
		}

		public BoolData NeedSendRaidLockEndAnalytics
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedSendRaidLockEndAnalytics_003Ek__BackingField;
			}
		}
	}
}
