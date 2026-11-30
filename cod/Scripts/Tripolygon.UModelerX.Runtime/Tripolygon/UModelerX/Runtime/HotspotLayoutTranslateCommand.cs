using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotLayoutTranslateCommand : HotspotCommand
	{
		[SerializeField]
		private int selectedHotspotIndexing;

		[SerializeField]
		private HotspotLayout translateHotspotLayout;

		public int SelectedHotspotIndexing
		{
			get
			{
				return 0;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public void UpdateHotspotData()
		{
		}

		public HotspotLayout GetModifyHotspotLayout()
		{
			return null;
		}

		public override void BackupData()
		{
		}
	}
}
