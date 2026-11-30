using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ClearRiggingCommand : RiggingCommand
	{
		public BoneWeight[] backupBoneWeights;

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

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public ClearRiggingCommand(UModelerXEditableMesh modeler)
		{
		}
	}
}
