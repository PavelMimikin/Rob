using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.SettlementBuilding
{
	[BinarySerializable]
	public class SettlementBuildingDefensePointsBonusDescription
	{
		[CompilerGenerated]
		private readonly int _003CMainBuildingPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003COutbuildingPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompoundWallPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSettlementLocationEntityPoints_003Ek__BackingField;

		public int MainBuildingPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingPoints_003Ek__BackingField;
			}
		}

		public int OutbuildingPoints
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingPoints_003Ek__BackingField;
			}
		}

		public int CompoundWallPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallPoints_003Ek__BackingField;
			}
		}

		public int SettlementLocationEntityPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementLocationEntityPoints_003Ek__BackingField;
			}
		}

		public SettlementBuildingDefensePointsBonusDescription(int mainBuildingPoints, int outbuildingPoints, int compoundWallPoints, int settlementLocationEntityPoints)
		{
		}
	}
}
