using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TranslateElementsIndividuallyCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private Matrix4x4 worldToLocalMat;

		[TupleElementNames(new string[] { "uvChannel", "barycentricCoords" })]
		private Dictionary<int, ValueTuple<int, List<BarycentricCoords>>> UVFaceDictionary;

		[field: SerializeField]
		public EdMesh EdMesh { get; protected set; }

		[field: SerializeField]
		private Vector3[] Positions { get; set; }

		[field: SerializeField]
		private Quaternion Rotation { get; set; }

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
		public int[] TestLoopIDs { get; set; }

		[field: SerializeField]
		public Vector3[] OriginalPositions { get; set; }

		[field: SerializeField]
		public int[] SoftVertexIDs { get; set; }

		[field: SerializeField]
		public float[] SoftVertexWeights { get; set; }

		[field: SerializeField]
		public Vector3[] SoftOriginalPositions { get; set; }

		[field: SerializeField]
		public int[] UpdateTriangulateFaceIDs { get; set; }

		[field: SerializeField]
		public bool PreserveUV { get; set; }

		[field: SerializeField]
		public int[] UVIDs { get; set; }

		[field: SerializeField]
		public Vector2[] OriginalUVs { get; set; }

		[field: SerializeField]
		public Vector2[] TransUVs { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public bool UpdatePositions(Vector3[] deltas, Vector3[] softdeltas, bool isRedo = false)
		{
			return false;
		}

		protected void UpdateLoops(bool updateRotation)
		{
		}

		protected void InitTransform(Vector3 inPivotPos, Quaternion inPivotRotation)
		{
		}

		protected override EdMesh GetEdMesh()
		{
			return null;
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public TranslateElementsIndividuallyCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Dictionary<int, float> inSoftVertices, Vector3 inPivotPos, bool preserveUV)
		{
		}

		public TranslateElementsIndividuallyCommand(EdMesh inEdMesh, UModelerXEditableMesh modelerMesh, List<int> inVertexIDs, Dictionary<int, float> inSoftVertices, Vector3 inPivotPos, Quaternion inPivotRotation, bool preserveUV)
		{
		}
	}
}
