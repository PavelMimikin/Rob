using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RotationCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private Matrix4x4 worldToLocalMat;

		[field: SerializeField]
		public EdMesh EdMesh { get; protected set; }

		[field: SerializeField]
		private Vector3 Position { get; set; }

		[field: SerializeField]
		public Quaternion Rotation { get; set; }

		[field: SerializeField]
		private Vector3 Scale { get; set; }

		[field: SerializeField]
		public Vector3 PivotPos { get; set; }

		[field: SerializeField]
		public Quaternion PivotRotation { get; set; }

		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public int[] LoopIDs { get; set; }

		[field: SerializeField]
		public Vector3[] OriginalPositions { get; set; }

		[field: SerializeField]
		public int[] UpdateTriangulateFaceIDs { get; set; }

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public bool UpdateFromToRotation(Vector3 fromDireciton, Vector3 toDirection, bool isRedo = false)
		{
			return false;
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected void UpdateLoops()
		{
		}

		protected override EdMesh GetEdMesh()
		{
			return null;
		}

		protected void InitTransform(Vector3 inPivotPos, Quaternion inPivotRotation)
		{
		}

		public RotationCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Vector3 inPivotPos)
		{
		}

		public RotationCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Vector3 inPivotPos, Quaternion inPivotRotation)
		{
		}
	}
}
