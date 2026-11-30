using System;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.RobberAuthority
{
	[BinarySerializable]
	public class RobberAuthorityLevelDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly Func<RobberAuthorityLevelDescription> _003CNextLevelFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPointsRequired_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CExchangeCargoRevenueAdditiveModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSellLootRevenueAdditiveModifier_003Ek__BackingField;

		public Func<RobberAuthorityLevelDescription> NextLevelFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CNextLevelFunc_003Ek__BackingField;
			}
		}

		public RobberAuthorityLevelDescription NextLevel
		{
			get
			{
				return null;
			}
		}

		public int PointsRequired
		{
			[CompilerGenerated]
			get
			{
				return _003CPointsRequired_003Ek__BackingField;
			}
		}

		public float ExchangeCargoRevenueAdditiveModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeCargoRevenueAdditiveModifier_003Ek__BackingField;
			}
		}

		public float SellLootRevenueAdditiveModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CSellLootRevenueAdditiveModifier_003Ek__BackingField;
			}
		}

		public bool IsMaxLevel
		{
			get
			{
				return false;
			}
		}

		public RobberAuthorityLevelDescription(string id, int index, Func<RobberAuthorityLevelDescription> nextLevelFunc, int pointsRequired, float exchangeCargoRevenueAdditiveModifier, float sellLootRevenueAdditiveModifier)
			: base(null, 0)
		{
		}
	}
}
