using System.Runtime.CompilerServices;
using Models.References.SettlementBuilding;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class SettlementBuildingParams
	{
		[CompilerGenerated]
		private readonly SettlementBuildingBonusDescription _003CBonus_003Ek__BackingField;

		public SettlementBuildingBonusDescription Bonus
		{
			[CompilerGenerated]
			get
			{
				return _003CBonus_003Ek__BackingField;
			}
		}

		public SettlementBuildingParams(SettlementBuildingBonusDescription bonus)
		{
		}
	}
}
