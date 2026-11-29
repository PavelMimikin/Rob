using System;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.RobberAuthority;

[BinarySerializable]
public class RobberAuthorityLevelDescription : EnumItem
{
	public Func<RobberAuthorityLevelDescription> NextLevelFunc { get; }

	public RobberAuthorityLevelDescription NextLevel => null;

	public int PointsRequired { get; }

	public float ExchangeCargoRevenueAdditiveModifier { get; }

	public float SellLootRevenueAdditiveModifier { get; }

	public bool IsMaxLevel => false;

	public RobberAuthorityLevelDescription(string id, int index, Func<RobberAuthorityLevelDescription> nextLevelFunc, int pointsRequired, float exchangeCargoRevenueAdditiveModifier, float sellLootRevenueAdditiveModifier)
		: base(null, 0)
	{
	}
}
