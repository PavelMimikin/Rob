using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVMuiltiChannelEnable : UVEditorCommand
	{
		public int UVChannel { get; set; }

		public bool ChannelEnable { get; set; }

		public bool BackupChannelEnable { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public override void BackupData()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public UVMuiltiChannelEnable(UModelerXEditableMesh modelerMesh, int uvChannel, bool channelEnable)
		{
		}
	}
}
