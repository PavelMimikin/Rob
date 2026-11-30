using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Data
{
	public class ClanBattleData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<ClanBattlePhaseDescription> _003CPhase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPhaseEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanConquestObjectTypeDescription> _003CConquestObjectType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SectorDescription> _003CConquestSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleTeamData _003CDefenders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleTeamData _003CAttackers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CFlagCaptureProgress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsFlagCapturePause_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanBattleTeamDescription> _003CWinner_003Ek__BackingField;

		public IPrimitiveData<ClanBattlePhaseDescription> Phase
		{
			[CompilerGenerated]
			get
			{
				return _003CPhase_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PhaseEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPhaseEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanConquestObjectTypeDescription> ConquestObjectType
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestObjectType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SectorDescription> ConquestSector
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestSector_003Ek__BackingField;
			}
		}

		public ClanBattleTeamData Defenders
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenders_003Ek__BackingField;
			}
		}

		public ClanBattleTeamData Attackers
		{
			[CompilerGenerated]
			get
			{
				return _003CAttackers_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> FlagCaptureProgress
		{
			[CompilerGenerated]
			get
			{
				return _003CFlagCaptureProgress_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsFlagCapturePause
		{
			[CompilerGenerated]
			get
			{
				return _003CIsFlagCapturePause_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanBattleTeamDescription> Winner
		{
			[CompilerGenerated]
			get
			{
				return _003CWinner_003Ek__BackingField;
			}
		}
	}
}
