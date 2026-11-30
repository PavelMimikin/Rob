using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CreateUVCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private int newUVID;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int VertexID { get; set; }

		[field: SerializeField]
		public Vector2 UVPos { get; set; }

		[field: SerializeField]
		public int NewUVID { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public override void BackupData()
		{
		}

		public CreateUVCommand()
		{
		}

		public CreateUVCommand(int inVertexID, Vector2 inUVPos)
		{
		}
	}
}
