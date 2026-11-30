using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RadialArrayFacesCommand : UMXCompositeCommand
	{
		private bool rotationConstraints;

		private Vector3 targetCenter;

		private Vector3 rotationCenter;

		private List<Quaternion> rotations;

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

		public RadialArrayFacesCommand()
		{
		}

		public RadialArrayFacesCommand(List<int> inFaceIDs, List<Quaternion> rotations, Vector3 targetCenter, Vector3 rotationCenter, bool rotationConstraints, bool bInSelectFaces = true)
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

		private void ArrayVertices(List<int> vertexIDs, Quaternion rotation)
		{
		}

		private void DuplicateUVs(List<int> newVertexIDs, List<int> uvIDs)
		{
		}
	}
}
