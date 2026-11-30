using System.Runtime.CompilerServices;

namespace ClientCore.ReplicationDebug
{
	public class DebugBattleReplicationModel
	{
		[CompilerGenerated]
		private readonly ReplicationSequencesModel _003CDataSequences_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReplicationSequencesModel _003CPacketsSequences_003Ek__BackingField;

		public bool IsDataDebugEnabled { get; set; }

		public ReplicationSequencesModel DataSequences
		{
			[CompilerGenerated]
			get
			{
				return _003CDataSequences_003Ek__BackingField;
			}
		}

		public bool IsPacketsDebugEnabled { get; set; }

		public ReplicationSequencesModel PacketsSequences
		{
			[CompilerGenerated]
			get
			{
				return _003CPacketsSequences_003Ek__BackingField;
			}
		}

		public DebugBattleReplicationModel(bool isDataDebugEnabled = false, bool isPacketsDebugEnabled = false)
		{
		}
	}
}
