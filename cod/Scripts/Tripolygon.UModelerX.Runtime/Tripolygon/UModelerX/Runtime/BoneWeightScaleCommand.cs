using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class BoneWeightScaleCommand : UMXModelerCommandBase
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public List<int> VertexIDs { get; set; }

		[field: SerializeField]
		public int BoneIndex { get; set; }

		[field: SerializeField]
		public float BoneScale { get; set; }

		[field: SerializeField]
		public bool RemoveBone { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public BoneWeightScaleCommand()
		{
		}

		public BoneWeightScaleCommand(IEnumerable<int> inVertexIDs, int inBoneIndex, float inBoneScale)
		{
		}

		public override void BackupData()
		{
		}
	}
}
