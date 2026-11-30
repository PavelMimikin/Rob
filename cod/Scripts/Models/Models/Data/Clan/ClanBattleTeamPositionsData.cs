using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Models.LocationBounds;
using Models.References.ClanBattle;

namespace Models.Data.Clan
{
	public class ClanBattleTeamPositionsData : ReferenceMapData<ClanBattleMemberSlotDescription, ClanBattleCharacterPositionData>
	{
		public ClanBattleTeamPositionsData(LocationBoundsModel locationBoundsModel)
			: base((IEnum<ClanBattleMemberSlotDescription>)null, (Func<ClanBattleMemberSlotDescription, ClanBattleCharacterPositionData>)null)
		{
		}
	}
}
