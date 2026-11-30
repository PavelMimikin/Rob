using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillFaceCommand : UMXModelerCommandBase
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int FaceID { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		internal override void OnPostUndo()
		{
		}

		public override bool Verify()
		{
			return false;
		}

		public KillFaceCommand()
		{
		}

		public KillFaceCommand(int inFaceID)
		{
		}

		public override void BackupData()
		{
		}
	}
}
