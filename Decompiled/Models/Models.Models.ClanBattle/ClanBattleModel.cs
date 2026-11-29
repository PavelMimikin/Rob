using System.Collections.Generic;
using Models.Data;
using Models.Data.Clan;
using Models.Models.ClanBattleFlagCapture;
using Models.Models.ClanBattlePhase;
using Models.Models.ClanBattleTeam;
using Models.Models.PrimitiveModel;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Models.ClanBattle;

public class ClanBattleModel
{
	private readonly Dictionary<ClanBattleTeamDescription, ClanBattleTeamModel> _teams;

	public IPrimitiveModel<ClanConquestObjectTypeDescription> ConquestObjectTypeModel { get; }

	public IPrimitiveModel<SectorDescription> ConquestSectorModel { get; }

	public ClanBattleTierDescription ClanBattleTier => null;

	public ClanBattleTeamModel this[ClanBattleTeamDescription team] => null;

	public ClanBattleTeamModel Attacker { get; }

	public ClanBattleTeamModel Defender { get; }

	public ClanBattlePhaseModel Phase { get; }

	public ClanBattleFlagCaptureModel FlagCapture { get; }

	public IPrimitiveModel<ClanBattleTeamDescription> Winner { get; }

	public ClanBattleModel(ClanBattleData clanBattleData, ClanBattleTeamPositionsData attackersTeamPositionsData, ClanBattleTeamPositionsData defendersTeamPositionsData)
	{
	}
}
