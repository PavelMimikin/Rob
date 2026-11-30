using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotLayoutDeleteCommand : HotspotCommand
	{
		[SerializeField]
		private int SelectedHotspotIndexing;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public override void BackupData()
		{
		}
	}
}
