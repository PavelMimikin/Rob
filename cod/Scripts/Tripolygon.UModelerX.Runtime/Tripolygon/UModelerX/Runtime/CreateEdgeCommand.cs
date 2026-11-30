using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CreateEdgeCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private int newEdgeID;

		[SerializeField]
		private bool bNewEdgeAliveBeforeRemoval;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public bool IsNewEdgeAliveBeforeRemoval
		{
			get
			{
				return false;
			}
		}

		[field: SerializeField]
		public int V0ID { get; set; }

		[field: SerializeField]
		public int V1ID { get; set; }

		[field: SerializeField]
		public int ReservedEdgeID { get; set; }

		[field: SerializeField]
		public int NewEdgeID { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public CreateEdgeCommand()
		{
		}

		public CreateEdgeCommand(int inV0ID, int inV1ID, int inReservedEdgeID = -1)
		{
		}

		public override void BackupData()
		{
		}
	}
}
