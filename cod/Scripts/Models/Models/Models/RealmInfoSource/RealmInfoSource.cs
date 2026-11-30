using System;

namespace Models.Models.RealmInfoSource
{
	[Flags]
	public enum RealmInfoSource : byte
	{
		None = 0,
		SettlementPopulation = 1,
		OwnedSettlements = 2,
		ClanConquestSectors = 4,
		ClanConquestObjects = 8,
		ChatMessages = 0x10,
		LastCreatedRealm = 0x20
	}
}
