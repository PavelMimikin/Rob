using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class ClanBattlePhaseTimesConfig
	{
		[CompilerGenerated]
		private readonly long _003CPreparationTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CProcessTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCompletionTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTotalTime_003Ek__BackingField;

		public long PreparationTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPreparationTime_003Ek__BackingField;
			}
		}

		public long ProcessTime
		{
			[CompilerGenerated]
			get
			{
				return _003CProcessTime_003Ek__BackingField;
			}
		}

		public long CompletionTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCompletionTime_003Ek__BackingField;
			}
		}

		public long TotalTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTotalTime_003Ek__BackingField;
			}
		}

		public ClanBattlePhaseTimesConfig(long preparationTime, long processTime, long completionTime)
		{
		}

		public long GetPhaseDurationTime(ClanBattlePhaseDescription phase)
		{
			return 0L;
		}
	}
}
