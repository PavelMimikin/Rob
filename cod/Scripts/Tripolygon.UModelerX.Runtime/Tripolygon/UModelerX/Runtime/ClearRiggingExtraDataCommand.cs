using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ClearRiggingExtraDataCommand<T> : UMXModelerCommandBase where T : class, IRiggingBoneExtraData
	{
		[SerializeField]
		private List<int> index;

		[SerializeField]
		private List<T> backupData;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
