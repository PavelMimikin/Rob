using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVUpdateFaceUnwrapCommand : UVEditorCommand
	{
		[SerializeField]
		internal byte[] RestoreUnwrappedChannels;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public override void BackupData()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public UVUpdateFaceUnwrapCommand(IEnumerable<int> inFaceIDs)
		{
		}
	}
}
