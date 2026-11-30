using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.ClanBattle
{
	public class ClanBattlePhaseDescription : EnumItem
	{
		private static readonly Enum<ClanBattlePhaseDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CIsTeamZonesBlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsFlagCaptureActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsEndWhenTeamKilled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CUpdateCharacterLeaveStateOnRemove_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattlePhaseDescription _003CPreparation_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattlePhaseDescription _003CProcess_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanBattlePhaseDescription _003CCompletion_003Ek__BackingField;

		public static ReadOnlyEnum<ClanBattlePhaseDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool IsTeamZonesBlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTeamZonesBlocked_003Ek__BackingField;
			}
		}

		public bool IsFlagCaptureActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsFlagCaptureActive_003Ek__BackingField;
			}
		}

		public bool IsEndWhenTeamKilled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEndWhenTeamKilled_003Ek__BackingField;
			}
		}

		public bool UpdateCharacterLeaveStateOnRemove
		{
			[CompilerGenerated]
			get
			{
				return _003CUpdateCharacterLeaveStateOnRemove_003Ek__BackingField;
			}
		}

		public bool CanKickCharacter
		{
			get
			{
				return false;
			}
		}

		public bool CanCharacterEnter
		{
			get
			{
				return false;
			}
		}

		public bool CanCharacterLeave
		{
			get
			{
				return false;
			}
		}

		public bool IsPreparation
		{
			get
			{
				return false;
			}
		}

		public bool HasNextPhase
		{
			get
			{
				return false;
			}
		}

		public ClanBattlePhaseDescription NextPhase
		{
			get
			{
				return null;
			}
		}

		public static ClanBattlePhaseDescription Preparation
		{
			[CompilerGenerated]
			get
			{
				return _003CPreparation_003Ek__BackingField;
			}
		}

		public static ClanBattlePhaseDescription Process
		{
			[CompilerGenerated]
			get
			{
				return _003CProcess_003Ek__BackingField;
			}
		}

		public static ClanBattlePhaseDescription Completion
		{
			[CompilerGenerated]
			get
			{
				return _003CCompletion_003Ek__BackingField;
			}
		}

		private ClanBattlePhaseDescription(string id, bool isTeamZonesBlocked, bool isFlagCaptureActive, bool isEndWhenTeamKilled, bool updateCharacterLeaveStateOnRemove)
			: base(null, 0)
		{
		}
	}
}
