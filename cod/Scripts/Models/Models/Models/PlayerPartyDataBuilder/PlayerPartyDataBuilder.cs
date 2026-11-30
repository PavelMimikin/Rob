using System;
using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.Data;
using Models.Data.Party;
using Models.Models.LocationBounds;
using Models.Models.WorldEntities;
using Models.References.Location;
using Models.References.Party;

namespace Models.Models.PlayerPartyDataBuilder
{
	public class PlayerPartyDataBuilder : IPlayerPartyDataBuilder
	{
		private readonly LocationBoundsModel _locationBoundsModel;

		private readonly LocationDescription _locationDescription;

		private readonly ReadOnlyEnum<PartyMemberSlotDescription> _enum;

		public PlayerPartyDataBuilder(LocationBoundsModel locationBoundsModel, LocationDescription locationDescription)
		{
		}

		private static ReadOnlyEnum<PartyMemberSlotDescription> BuildEnum()
		{
			return null;
		}

		public PlayerPartyData BuildPartyData(int playerEntityId, BattlePartyData partyData, IEnumerable<int> partyMembers, IDictionary<int, BattleCharacterData> charactersData, IDictionary<int, PlayerBattleData> playersData, WorldEntitiesModel worldEntitiesModel)
		{
			return null;
		}

		public PlayerPartyData BuildSingleMemberPartyData(BattlePartyData partyData)
		{
			return null;
		}

		public PlayerPartyData BuildNoPartyData()
		{
			return null;
		}

		public PlayerPartyData BuildClientData()
		{
			return null;
		}

		private ValueTuple<IPrimitiveData<int>, IPrimitiveData<int>, IPrimitiveData<int>, IPrimitiveData<int>> BuildTransformData()
		{
			return default(ValueTuple<IPrimitiveData<int>, IPrimitiveData<int>, IPrimitiveData<int>, IPrimitiveData<int>>);
		}
	}
}
