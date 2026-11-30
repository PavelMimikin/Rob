using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CreateVertexCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private int newVertexID;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public Vector3 Pos { get; set; }

		[field: SerializeField]
		public int NewVertexID { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public CreateVertexCommand()
		{
		}

		public CreateVertexCommand(Vector3 inPos)
		{
		}
	}
}
