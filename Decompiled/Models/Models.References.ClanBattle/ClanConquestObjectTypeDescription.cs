using System;
using Models.References.Realm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanConquestObjectTypeDescription : MyEnumItem
{
	public float LaunderingDirtyCashPerPeriodModifier { get; }

	public int ClanBattleBetMinAmount { get; }

	public int CashReward { get; }

	public Func<ClanBattleTierDescription> ClanBattleTierFunc { get; }

	public ClanBattleTierDescription ClanBattleTier => null;

	public RealmVersionedBoolValues IsEnabled { get; }

	public ClanConquestObjectTypeDescription(string id, int index, float launderingDirtyCashPerPeriodModifier, int clanBattleBetMinAmount, int cashReward, Func<ClanBattleTierDescription> clanBattleTierFunc, RealmVersionedBoolValues isEnabled)
		: base(null, 0)
	{
	}
}
