using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private RiggingDataBackup prevRiggingData;

		protected override void OnPreExecute()
		{
		}

		internal override void OnPostUndo()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
