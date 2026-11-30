using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMeshBackup : PartialEdMesh, ISerializationCallbackReceiver
	{
		protected EdMeshIDSet backupCacheIDSet;

		protected Dictionary<int, int> BackupVertexIndex;

		protected Dictionary<int, int> BackupEdgeIndex;

		protected Dictionary<int, int> BackupLoopIndex;

		protected Dictionary<int, int> BackupFaceIndex;

		protected Dictionary<int, int> BackupFaceHoleIndex;

		protected Dictionary<int, int> BackupUVIndex;

		protected Dictionary<int, int> BackupFaceUVParamIndex;

		protected Dictionary<int, int> BackupFaceColorIndex;

		protected Dictionary<int, int> BackupFaceHotspotIndex;

		protected Dictionary<int, int> BackupFaceTriangulationHintIndex;

		protected Dictionary<int, int> BackupLoopCustomNormalIndex;

		protected Dictionary<int, int> BackupEdgeFlagIndex;

		public EdMeshIDSet BackupCacheIDSet
		{
			get
			{
				return null;
			}
		}

		public bool BackupCacheChecker { get; set; }

		public void BackupVertex(int vertexID, EdMesh edMesh)
		{
		}

		public void BackupVertices(IEnumerable<int> vertexIDs, EdMesh edMesh)
		{
		}

		public void BackupVertexModified(int vertexID, EdMesh edMesh)
		{
		}

		public void BackupLoop(int loopID, EdMesh edMesh)
		{
		}

		public void BackupLoops(IEnumerable<int> loopIDs, EdMesh edMesh)
		{
		}

		public void BackupEdge(int edgeID, EdMesh edMesh)
		{
		}

		public void BackupEdges(IEnumerable<int> edgeIDs, EdMesh edMesh)
		{
		}

		public void BackupFace(int inFaceID, EdMesh edMesh)
		{
		}

		public void BackupFaces(IEnumerable<int> inFaceIDs, EdMesh edMesh)
		{
		}

		public void BackupFaceHole(int inFaceHoleID, EdMesh edMesh)
		{
		}

		public void BackupFaceHoles(IEnumerable<int> inFaceHoleIDs, EdMesh edMesh)
		{
		}

		public void BackupUV(int inUVID, EdMesh edMesh)
		{
		}

		public void BackupUVs(IEnumerable<int> inUVIDs, EdMesh edMesh)
		{
		}

		public virtual void FlushBackupCache(EdMesh edMesh)
		{
		}

		public override void Clear()
		{
		}

		public override void AddVertex(int vertexID, EdMesh edMesh)
		{
		}

		public override void AddEdge(int edgeID, EdMesh edMesh)
		{
		}

		public override void AddLoop(int loopID, EdMesh edMesh)
		{
		}

		public override void AddFace(int faceID, EdMesh edMesh)
		{
		}

		public override void AddFaceHole(int holeID, EdMesh edMesh)
		{
		}

		public override void AddUV(int uvID, EdMesh edMesh)
		{
		}

		public void SaveVertexPreCheck(int vertexID, EdMesh edMesh)
		{
		}

		public void SaveVertex(int vertexID, EdMesh edMesh)
		{
		}

		public void SaveEdge(int edgeID, EdMesh edMesh)
		{
		}

		public void SaveFace(int inFaceID, EdMesh edMesh)
		{
		}

		public void SaveFaceHole(int inFaceHoleID, EdMesh edMesh)
		{
		}

		public void SaveLoop(int inLoopID, EdMesh edMesh)
		{
		}

		public void SaveUV(int inUVID, EdMesh edMesh)
		{
		}

		public int TryGetVertexIndex(int vertexID)
		{
			return 0;
		}

		public int TryGetUVIndex(int uvID)
		{
			return 0;
		}

		public int TryGetLoopIndex(int loopID)
		{
			return 0;
		}

		public int TryGetEdgeIndex(int edgeID)
		{
			return 0;
		}

		public int TryGetFaceIndex(int faceID)
		{
			return 0;
		}

		public int TryGetFaceUVParamIndex(int faceID)
		{
			return 0;
		}

		public int TryGetFaceColorIndex(int faceID)
		{
			return 0;
		}

		public int TryGetFaceTriangulationHintIndex(int faceID)
		{
			return 0;
		}

		protected virtual void UpdateIDSet()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}
	}
}
