using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CreateVerticesCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private int[] newVertexIDs;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public Vector3[] Positions { get; set; }

		[field: SerializeField]
		public bool[] ValidationTable { get; set; }

		[field: SerializeField]
		public int[] NewVertexIDs { get; private set; }

		protected override EdMesh GetEdMesh()
		{
			return null;
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected override void OnAfterDeserialize()
		{
		}

		protected override void OnBeforeSerialize()
		{
		}

		public CreateVerticesCommand(Vector3[] inPositions, bool[] inValidationTable = null)
		{
		}

		public CreateVerticesCommand(List<Vector3> inPositions, List<bool> inValidationTable = null)
		{
		}
	}
}
