using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillFaceCommandComposite : UMXCompositeCommand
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

		protected override void ExecuteCommandsImpl()
		{
		}

		public override bool Verify()
		{
			return false;
		}

		public KillFaceCommandComposite()
		{
		}

		public KillFaceCommandComposite(int inFaceID)
		{
		}

		public override void BackupData()
		{
		}
	}
}
