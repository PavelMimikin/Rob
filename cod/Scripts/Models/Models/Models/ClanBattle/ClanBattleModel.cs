using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.Data.Clan;
using Models.Models.ClanBattleFlagCapture;
using Models.Models.ClanBattlePhase;
using Models.Models.ClanBattleTeam;
using Models.Models.PrimitiveModel;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Models.Models.ClanBattle
{
	public class ClanBattleModel
	{
		private readonly Dictionary<ClanBattleTeamDescription, ClanBattleTeamModel> _teams;

		[CompilerGenerated]
		private readonly IPrimitiveModel<ClanConquestObjectTypeDescription> _003CConquestObjectTypeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<SectorDescription> _003CConquestSectorModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleTeamModel _003CAttacker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleTeamModel _003CDefender_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattlePhaseModel _003CPhase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClanBattleFlagCaptureModel _003CFlagCapture_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<ClanBattleTeamDescription> _003CWinner_003Ek__BackingField;

		public IPrimitiveModel<ClanConquestObjectTypeDescription> ConquestObjectTypeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestObjectTypeModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<SectorDescription> ConquestSectorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConquestSectorModel_003Ek__BackingField;
			}
		}

		public ClanBattleTierDescription ClanBattleTier
		{
			get
			{
				return null;
			}
		}

		public ClanBattleTeamModel this[ClanBattleTeamDescription team]
		{
			get
			{
				return null;
			}
		}

		public ClanBattleTeamModel Attacker
		{
			[CompilerGenerated]
			get
			{
				return _003CAttacker_003Ek__BackingField;
			}
		}

		public ClanBattleTeamModel Defender
		{
			[CompilerGenerated]
			get
			{
				return _003CDefender_003Ek__BackingField;
			}
		}

		public ClanBattlePhaseModel Phase
		{
			[CompilerGenerated]
			get
			{
				return _003CPhase_003Ek__BackingField;
			}
		}

		public ClanBattleFlagCaptureModel FlagCapture
		{
			[CompilerGenerated]
			get
			{
				return _003CFlagCapture_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<ClanBattleTeamDescription> Winner
		{
			[CompilerGenerated]
			get
			{
				return _003CWinner_003Ek__BackingField;
			}
		}

		public ClanBattleModel(ClanBattleData clanBattleData, ClanBattleTeamPositionsData attackersTeamPositionsData, ClanBattleTeamPositionsData defendersTeamPositionsData)
		{
		}
	}
}
