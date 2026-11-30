using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class FaceNormalCommand : UMXModelerCommandBase
	{
		[SerializeField]
		public EdLoopNormal[] Normals;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public EdMesh EdMesh { get; protected set; }

		[field: SerializeField]
		public int[] LoopIDs { get; set; }

		[field: SerializeField]
		public bool SetNormal { get; set; }

		[field: SerializeField]
		public EdLoopNormal[] BackupNormals { get; set; }

		public void UpdateRotation(Quaternion inDeltaRotation)
		{
		}

		private void SetNormals(EdLoopNormal[] loopNormals)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected void UpdateLoops()
		{
		}

		protected override EdMesh GetEdMesh()
		{
			return null;
		}

		public override void BackupData()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}
	}
}
