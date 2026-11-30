using ClientCore.CharacterSlotsModel;
using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Clan.Model;
using Game.Global.Party;
using Models.Models.BattleCharacter;
using Models.Models.RegionUserBattleRoom;
using Models.References;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterPingMarkerModelUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PingMarkerCollidersModel _pingMarkerCollidersModel;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly ClanModel _clanModel;

		private readonly CapsuleCollider _collider;

		private readonly PartyModel _partyModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		private PingMarkTypeDescription _result;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		public CharacterPingMarkerModelUpdater(BattleModel battleModel, IRegisterDisposable registerDisposable, CapsuleCollider collider, BattleCharacterModel battleCharacterModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
