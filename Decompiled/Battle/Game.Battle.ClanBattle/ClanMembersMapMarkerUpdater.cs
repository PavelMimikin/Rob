using System.Collections.Generic;
using ClientCore.CharacterSlotsModel;
using Core;
using Core.Updater;
using Game.Battle.Map;
using Game.Global.Character;
using Game.Global.Party;
using Models.Models.ClanBattleMember;
using Models.References.ClanBattle;

namespace Game.Battle.ClanBattle;

public class ClanMembersMapMarkerUpdater : IUpdater
{
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

	private readonly MapMarkersModel _mapMarkersModel;

	private readonly PartyModel _partyModel;

	private readonly ClientCharacterSlotsModel _characterSlotsModel;

	private readonly Dictionary<ClanBattleMemberModel, (MovableMapMarkerModel MapModel, LerpPositionModel PositionModel)> _models;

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
