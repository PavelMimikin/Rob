using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Replication
{
	[BinarySerializable]
	public class ReplicationGridLayerDescription
	{
		[CompilerGenerated]
		private readonly int _003CCellSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStartReplicationRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStopReplicationRadius_003Ek__BackingField;

		public int CellSize
		{
			[CompilerGenerated]
			get
			{
				return _003CCellSize_003Ek__BackingField;
			}
		}

		public int StartReplicationRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CStartReplicationRadius_003Ek__BackingField;
			}
		}

		public int StopReplicationRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CStopReplicationRadius_003Ek__BackingField;
			}
		}

		public ReplicationGridLayerDescription(int cellSize, int startReplicationRadius, int stopReplicationRadius)
		{
		}
	}
}
