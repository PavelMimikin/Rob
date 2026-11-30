using System;
using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;
using UMX3rdParty.Clipper2Lib;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public class InsetCommand : EdMeshShelfCommand, IEdMeshShelfExecutor, IBoolean2DShelf
	{
		public int[][] BooleanFaceIDs;

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		private float Thickness { get; set; }

		[field: SerializeField]
		private bool Group { get; set; }

		[field: SerializeField]
		private bool Bridge { get; set; }

		[field: SerializeField]
		public List<int> FaceLoopVertexIDs { get; set; }

		[field: SerializeField]
		public List<int> FaceVerticesCounts { get; set; }

		[field: SerializeField]
		public List<Vector3> FaceNormals { get; set; }

		[field: SerializeField]
		public List<bool> FaceLoopEnables { get; set; }

		[field: SerializeField]
		public List<int> FaceGroupIDs { get; set; }

		[field: SerializeField]
		public List<bool> FaceGroupUnwrapped { get; set; }

		[field: SerializeField]
		public int GroupIndex { get; set; }

		[field: SerializeField]
		public List<int> RemakeFaceIDs { get; set; }

		[field: SerializeField]
		public List<int> RemakeEdgeIDs { get; set; }

		[field: SerializeField]
		public List<int> InnerAliveVertexIDs { get; set; }

		[field: SerializeField]
		public List<int> InsetVertexIDs { get; set; }

		[field: SerializeField]
		public List<Vector3> InsetVertexPoses { get; set; }

		[field: SerializeField]
		public List<Vector3> InsetVertexNormals { get; set; }

		[field: SerializeField]
		public List<int> InsetUVIDs { get; set; }

		[field: SerializeField]
		public List<int> FaceLoopUVIDs { get; set; }

		[field: SerializeField]
		public List<Vector2> InsetUVPoses { get; set; }

		[field: SerializeField]
		public List<Vector2> InsetUVDirections { get; set; }

		[field: SerializeField]
		public List<int> InsetFaceIDs { get; set; }

		private bool IsThickness
		{
			get
			{
				return false;
			}
		}

		int[][] IBoolean2DShelf.NewFaceIDs
		{
			get
			{
				return null;
			}
		}

		public void Assign(IEnumerable<int> inFaceIDs, float inThickness, bool inGroup, bool inBridge)
		{
		}

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		private Vector3 GetInsetNormal(Vector3 prevPos, Vector3 pos, Vector3 nextPos, Vector3 normal)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private Vector3 GetInsetVertexNormal(Vector3 pos, Vector3 nextPos, Vector3 normal)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private void CreateElement()
		{
		}

		private void CreateBridgedFaces()
		{
		}

		private void CreateBridgedGroupedFaces()
		{
		}

		private void CreateBridgelessFaces()
		{
		}

		private void ModifyElement()
		{
		}

		private Paths64 GetOffsetSolution(Path64 path, float k)
		{
			return null;
		}

		private float GetArea(Path64 path)
		{
			return 0f;
		}

		private int GetSolutionCount(Paths64 paths)
		{
			return 0;
		}
	}
}
