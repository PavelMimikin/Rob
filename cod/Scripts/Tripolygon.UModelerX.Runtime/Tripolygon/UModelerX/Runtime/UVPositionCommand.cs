using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class UVPositionCommand : UVEditorCommand
	{
		[SerializeField]
		internal int[] LoopIDs;

		[SerializeField]
		internal int[] UVIDs;

		[SerializeField]
		internal Vector2[] OriginalUVs;

		[field: SerializeField]
		public int UVChannel { get; set; }

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public override void BackupData()
		{
		}

		private void SaveUVs()
		{
		}

		protected void PlaneUnwrap(int faceID, PlaneEx plane)
		{
		}

		protected void UpdateLoops()
		{
		}
	}
}
