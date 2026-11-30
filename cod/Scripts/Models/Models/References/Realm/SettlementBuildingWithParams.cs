using System;
using System.Runtime.CompilerServices;
using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class SettlementBuildingWithParams
	{
		[CompilerGenerated]
		private readonly Func<SettlementBuildingDescription> _003CSettlementBuildingFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementBuildingParams _003CSettlementBuildingParams_003Ek__BackingField;

		public Func<SettlementBuildingDescription> SettlementBuildingFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementBuildingFunc_003Ek__BackingField;
			}
		}

		public SettlementBuildingDescription SettlementBuilding
		{
			get
			{
				return null;
			}
		}

		public SettlementBuildingParams SettlementBuildingParams
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementBuildingParams_003Ek__BackingField;
			}
		}

		public SettlementBuildingWithParams(Func<SettlementBuildingDescription> settlementBuildingFunc, SettlementBuildingParams settlementBuildingParams)
		{
		}

		public static SettlementBuildingWithParams New(SettlementBuildingDescription settlementBuilding, SettlementBuildingBonusDescription bonus)
		{
			return null;
		}
	}
}
