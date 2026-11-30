using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class WeightMirrorCommand : RiggingCommand
	{
		[SerializeField]
		private BoneWeight[] backupBoneWeights;

		[SerializeField]
		private RiggingData transRiggingData;

		[SerializeField]
		private BoneWeight[] transBoneWeights;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public PlaneEx MirrorPlane { get; set; }

		public override void BackupData()
		{
		}

		public override void RestoreData()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public WeightMirrorCommand()
		{
		}

		public WeightMirrorCommand(PlaneEx inMirrorPlane)
		{
		}
	}
}
