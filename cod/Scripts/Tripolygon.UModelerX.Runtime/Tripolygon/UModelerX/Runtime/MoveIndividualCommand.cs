using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MoveIndividualCommand : UMXModelerCommandBase
	{
		public enum Option
		{
			GizmoDefault = 0,
			IndividualNormal = 1,
			VertexNormal = 2,
			AverageNormal = 3
		}

		[SerializeField]
		private Matrix4x4 worldToLocalMat;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public float Distance { get; set; }

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public int[] LoopIDs { get; set; }

		[field: SerializeField]
		public int[] FaceNormalUpdateIDs { get; set; }

		[field: SerializeField]
		public Vector3[] OriginalPositions { get; set; }

		[field: SerializeField]
		public Vector3[] MoveNormalVector { get; set; }

		[field: SerializeField]
		public Option MoveOption { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public void UpdatePosition(bool isRedoing)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected void UpdateLoops()
		{
		}

		protected void InitTransform()
		{
		}

		public MoveIndividualCommand(UModelerXEditableMesh modeler, List<int> inVertexIDs, List<int> inFaceIDs, List<Vector3> inNormals, Option inMoveOption)
		{
		}

		internal virtual void InvalidateData()
		{
		}
	}
}
