using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ResetPosesCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private bool backup;

		[SerializeField]
		private UMXTRS[] backupUMXTRS;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
