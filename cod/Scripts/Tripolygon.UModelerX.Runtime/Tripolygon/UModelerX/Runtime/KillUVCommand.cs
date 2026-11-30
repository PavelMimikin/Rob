using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillUVCommand : UMXModelerCommandBase
	{
		[field: SerializeField]
		public int UVID { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public override bool Verify()
		{
			return false;
		}

		public KillUVCommand(int inUVID)
		{
		}

		public override void BackupData()
		{
		}
	}
}
