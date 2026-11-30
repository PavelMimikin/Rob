using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingBoneRemapCommand : UMXModelerCommandBase
	{
		public List<int> weightIndexChanged;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public Transform ModelTransform { get; set; }

		[field: SerializeField]
		public Transform RootBone { get; set; }

		[field: SerializeField]
		public BoneWeight[] BackupBoneWeights { get; set; }

		[field: SerializeField]
		public RiggingData newRiggingData { get; set; }

		[field: SerializeField]
		public RiggingDataBackup backupRiggingData { get; set; }

		[field: SerializeField]
		public int[] BindBoneIndexModify { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public RiggingBoneRemapCommand(UModelerXEditableMesh inModeler, Transform rootBone)
		{
		}

		public override void BackupData()
		{
		}

		public override void RestoreData()
		{
		}
	}
}
