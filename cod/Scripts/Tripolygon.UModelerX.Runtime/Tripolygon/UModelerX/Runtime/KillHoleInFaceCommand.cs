using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillHoleInFaceCommand : UMXModelerCommandBase
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int FaceHoleID { get; set; }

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

		public KillHoleInFaceCommand()
		{
		}

		public KillHoleInFaceCommand(int inFaceHoleID)
		{
		}

		public override void BackupData()
		{
		}
	}
}
