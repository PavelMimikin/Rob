using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Roulette;

namespace Models.ReferencesProject.Descriptions.Roulette
{
	public static class RoulettePhaseDescriptions
	{
		private static readonly Enum<RoulettePhaseDescription> _enum;

		[CompilerGenerated]
		private static readonly RoulettePhaseDescription _003CBetsPhase_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RoulettePhaseDescription _003CRollingPhase_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RoulettePhaseDescription _003CDollyPhase_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RoulettePhaseDescription _003CRewardPhase_003Ek__BackingField;

		public static ReadOnlyEnum<RoulettePhaseDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static RoulettePhaseDescription BetsPhase
		{
			[CompilerGenerated]
			get
			{
				return _003CBetsPhase_003Ek__BackingField;
			}
		}

		public static RoulettePhaseDescription RollingPhase
		{
			[CompilerGenerated]
			get
			{
				return _003CRollingPhase_003Ek__BackingField;
			}
		}

		public static RoulettePhaseDescription DollyPhase
		{
			[CompilerGenerated]
			get
			{
				return _003CDollyPhase_003Ek__BackingField;
			}
		}

		public static RoulettePhaseDescription RewardPhase
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardPhase_003Ek__BackingField;
			}
		}

		private static RoulettePhaseDescription New(string id, long duration)
		{
			return null;
		}
	}
}
