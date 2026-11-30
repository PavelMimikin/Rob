using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Battle
{
	[BinarySerializable]
	public class BattleWorldConfig
	{
		[CompilerGenerated]
		private readonly long _003CDeadCharacterLeaveDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CArrestFinishedCharacterLeaveDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDeadCharacterRespawnDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSnapshotsHistorySize_003Ek__BackingField;

		public long DeadCharacterLeaveDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CDeadCharacterLeaveDelay_003Ek__BackingField;
			}
		}

		public long ArrestFinishedCharacterLeaveDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestFinishedCharacterLeaveDelay_003Ek__BackingField;
			}
		}

		public long DeadCharacterRespawnDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CDeadCharacterRespawnDelay_003Ek__BackingField;
			}
		}

		public int SnapshotsHistorySize
		{
			[CompilerGenerated]
			get
			{
				return _003CSnapshotsHistorySize_003Ek__BackingField;
			}
		}

		public BattleWorldConfig(long deadCharacterLeaveDelay, long arrestFinishedCharacterLeaveDelay, long deadCharacterRespawnDelay, int snapshotsHistorySize)
		{
		}
	}
}
