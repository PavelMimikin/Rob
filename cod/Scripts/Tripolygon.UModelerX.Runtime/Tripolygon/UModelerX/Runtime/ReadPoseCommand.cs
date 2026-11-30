using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ReadPoseCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private Vector3[] backupTRS;

		[SerializeField]
		private Vector3[] newTRS;

		[SerializeField]
		private int[] emptySlot;

		[SerializeField]
		public RiggingData riggingData;

		[SerializeField]
		public int slot;

		public override UMXCommandModificationType ModificationType
		{
			get
			{
				return UMXCommandModificationType.None;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		private void Apply(Vector3[] trs)
		{
		}

		public ReadPoseCommand(RiggingData riggingData, int slot)
		{
		}
	}
}
