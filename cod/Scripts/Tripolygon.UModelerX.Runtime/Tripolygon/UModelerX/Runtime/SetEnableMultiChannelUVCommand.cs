using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SetEnableMultiChannelUVCommand : UVEditorCommand
	{
		[SerializeField]
		public int UVChannel;

		[SerializeField]
		public bool ChannelEnable;

		[SerializeField]
		private bool ChannelEnableBackup;

		[SerializeField]
		private int[] multiUVChannelUVID;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public override void BackupData()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
