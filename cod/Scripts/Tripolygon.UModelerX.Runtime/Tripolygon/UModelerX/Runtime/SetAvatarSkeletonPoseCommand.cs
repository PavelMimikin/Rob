using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SetAvatarSkeletonPoseCommand : UMXModelerCommandBase
	{
		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public SetAvatarSkeletonPoseCommand()
		{
		}

		public SetAvatarSkeletonPoseCommand(UModelerXEditableMesh modelerMesh, int inBoneIndex)
		{
		}
	}
}
