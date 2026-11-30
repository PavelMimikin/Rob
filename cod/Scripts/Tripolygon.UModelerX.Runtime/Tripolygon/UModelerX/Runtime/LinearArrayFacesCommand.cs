using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class LinearArrayFacesCommand : UMXCompositeCommand
	{
		private List<Vector3> offsets;

		private Dictionary<int, int> arrayVertexIDDictionary;

		private Dictionary<int, int> arrayUVIDDictionary;

		private Dictionary<int, bool> inheritable;

		public bool IsGlue;

		private Dictionary<int, Vector3> backupVertexPosition;

		private Dictionary<int, Vector2> backupUVs;

		private Dictionary<int, List<int>> backupFaceVertexIDs;

		private Dictionary<int, List<int>> backupFaceHoleIDs;

		private Dictionary<int, Dictionary<int, List<int>>> backupFaceHoleVertexIDs;

		private Dictionary<int, Dictionary<int, List<int>>> backupFaceUVIDs;

		private Dictionary<int, Dictionary<int, Dictionary<int, List<int>>>> backupFaceHoleUVIDs;

		[field: SerializeField]
		public bool SelectFaces { get; set; }

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public List<int> ArrayFaceIDs { get; private set; }

		public LinearArrayFacesCommand()
		{
		}

		public LinearArrayFacesCommand(List<int> inFaceIDs, List<Vector3> offsets, bool bInSelectFaces = true)
		{
		}

		private void Initialize()
		{
		}

		private void Backup()
		{
		}

		public bool ArePolygonsOverlapping(PlaneEx planeEx, List<int> sourceVertexIDs, List<int> targetVertexIDs)
		{
			return false;
		}

		private bool HasSeparatingAxis(Vector3 normal, List<Vector2> poly1, List<Vector2> poly2)
		{
			return false;
		}

		private void ProjectPolygon(List<Vector2> polygon, Vector2 axis, out float min, out float max)
		{
			min = default(float);
			max = default(float);
		}

		private bool EqualNormals(IEnumerable<int> faceIDs)
		{
			return false;
		}

		protected override void ExecuteCommandsImpl()
		{
		}

		private void ArrayVertices(List<int> vertexIDs, Vector3 offset)
		{
		}

		private void DuplicateUVs(List<int> newVertexIDs, List<int> uvIDs)
		{
		}
	}
}
