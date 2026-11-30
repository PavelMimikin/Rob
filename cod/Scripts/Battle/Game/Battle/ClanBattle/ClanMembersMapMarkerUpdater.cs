using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.CharacterSlotsModel;
using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Global.Character;
using Game.Global.Party;
using Models.Models.ClanBattleMember;
using Models.References.ClanBattle;

namespace Game.Battle.ClanBattle
{
	public class ClanMembersMapMarkerUpdater : IUpdater
	{
		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly MapMarkersModel _mapMarkersModel;

		private readonly PartyModel _partyModel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		[TupleElementNames(new string[] { "MapModel", "PositionModel" })]
		private readonly Dictionary<ClanBattleMemberModel, ValueTuple<MovableMapMarkerModel, LerpPositionModel>> _models;

		private readonly HashSet<ClanBattleMemberModel> _modelsToRemove;

		private ClanBattleTeamDescription _team;

		public ClanMembersMapMarkerUpdater(ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, IRegisterDisposable registerDisposable, MapMarkersModel mapMarkersModel, PartyModel partyModel, ClientCharacterSlotsModel characterSlotsModel)
		{
		}

		public void Update()
		{
		}

		private bool IsShow(ClanBattleMemberModel model)
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
