using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotDefaultMagnificationCommand : HotspotCommand
	{
		[SerializeField]
		public float NewMagnification;

		[SerializeField]
		private float OldMagnification;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public void UpdateMagnification(float newMagnification)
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
