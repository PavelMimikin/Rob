using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Data;

public class ClanBattleData : CompositeData
{
	public IPrimitiveData<ClanBattlePhaseDescription> Phase { get; }

	public IPrimitiveData<long> PhaseEndTs { get; }

	public IPrimitiveData<ClanConquestObjectTypeDescription> ConquestObjectType { get; }

	public IPrimitiveData<SectorDescription> ConquestSector { get; }

	public ClanBattleTeamData Defenders { get; }

	public ClanBattleTeamData Attackers { get; }

	public IPrimitiveData<int> FlagCaptureProgress { get; }

	public IPrimitiveData<bool> IsFlagCapturePause { get; }

	public IPrimitiveData<ClanBattleTeamDescription> Winner { get; }
}
