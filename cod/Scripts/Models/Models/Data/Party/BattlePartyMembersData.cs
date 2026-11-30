using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Party;

namespace Models.Data.Party
{
	public class BattlePartyMembersData : ReferenceMapData<PartyMemberSlotDescription, BattlePartyMemberData>
	{
		public BattlePartyMembersData(ReadOnlyEnum<PartyMemberSlotDescription> @enum, Func<PartyMemberSlotDescription, BattlePartyMemberData> build)
			: base((IEnum<PartyMemberSlotDescription>)null, (Func<PartyMemberSlotDescription, BattlePartyMemberData>)null)
		{
		}
	}
}
