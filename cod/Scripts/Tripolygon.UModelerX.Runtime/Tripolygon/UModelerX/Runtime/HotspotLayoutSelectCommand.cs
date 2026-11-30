using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotLayoutSelectCommand : HotspotCommand
	{
		[SerializeField]
		public int NewSelectedHotspotIndexing;

		[SerializeField]
		private int OldSelectedHotspotIndexing;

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
