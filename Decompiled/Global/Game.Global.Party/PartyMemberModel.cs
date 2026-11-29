using Game.Global.Character;
using Models.Data.Party;
using Models.Models.BattleCharacter;
using Models.Models.PlayerBattle;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;
using UnityEngine;

namespace Game.Global.Party;

public class PartyMemberModel
{
	private readonly PartyMemberData _partyMemberData;

	public readonly LerpPositionModel PositionModel;

	public readonly CharacterRotationModel RotationModel;

	public readonly LerpPositionModel VehiclePositionModel;

	private IMemberBattleDataModel _characterInfo;

	private BattlePartyMemberData _battlePartyMemberData;

	public long PublicId => 0L;

	public string Nickname => null;

	public bool IsLeader => false;

	public bool IsExist => false;

	public bool IsInRealm => false;

	public bool IsInSettlement => false;

	public LocationDescription LocationCity => null;

	public SettlementDescription Settlement => null;

	public SectorDescription Sector => null;

	public SettlementDescription PlotSettlement => null;

	public SectorDescription PlotSector => null;

	public bool IsInRobbery => false;

	public bool IsInClanBattle => false;

	public PartyReadyCheckStatusDescription ReadyCheckStatusDescription => null;

	public bool IsParticipatingInPartyEnter => false;

	public string ClanTag => null;

	public int Index { get; }

	public PartyMemberModel(int index, PartyMemberData partyMemberData)
	{
	}

	public void SetPlayerInfo(BattleCharacterModel battleCharacterModel, PlayerBattleModel playerBattleModel)
	{
	}

	public void SetCharacterInfo(BattlePartyMemberData battlePartyMemberData)
	{
	}

	public bool TryGetCharacterInfo(out IMemberBattleDataModel characterInfo)
	{
		characterInfo = null;
		return false;
	}

	public void ClearInfo()
	{
	}

	public void SyncTransformByData()
	{
	}

	public void SyncVehicleTransformByData(PartyVehicleData partyVehicleData)
	{
	}

	public void SyncTransformByEntity(Vector3 position, float yaw)
	{
	}

	public void SyncVehicleTransformByEntity(Vector3 position)
	{
	}
}
