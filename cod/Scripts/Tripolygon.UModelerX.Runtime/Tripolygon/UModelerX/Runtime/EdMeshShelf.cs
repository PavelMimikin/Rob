using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMeshShelf : ScriptableObject
	{
		public enum ShelfStage
		{
			Initailize = 0,
			Backup = 1,
			KillElement = 2,
			CreateElement = 3,
			ModifyElement = 4,
			Done = 5
		}

		private enum LineFlow
		{
			Convex = 0,
			Strait = 1,
			Reverse = 2,
			Stop = 3
		}

		public EdMeshBackup backup;

		public EdMeshIDSet KillIDSet;

		public EdMeshIDSet CreateIDSet;

		public EdMeshModified modified;

		public EdMesh edMesh;

		[SerializeField]
		private ShelfStage stageClear;

		[SerializeField]
		private IEdMeshShelfExecutor edMeshShelfExecutor;

		private static HashSet<int> vertexChecker;

		private static HashSet<int> uvChecker;

		public void BackupVertex(int vertexID)
		{
		}

		public void BackupVertices(IEnumerable<int> vertexIDs)
		{
		}

		public void BackupVertexModified(int vertexID)
		{
		}

		public void BackupLoop(int loopID)
		{
		}

		public void BackupEdge(int edgeID)
		{
		}

		public void BackupEdges(IEnumerable<int> edgeIDs)
		{
		}

		public void BackupFace(int inFaceID)
		{
		}

		public void BackupFaces(IEnumerable<int> inFaceIDs)
		{
		}

		public void BackupFaceHole(int inFaceHoleID)
		{
		}

		public void BackupFaceHoles(IEnumerable<int> inFaceHoleIDs)
		{
		}

		public void BackupUV(int inUVID)
		{
		}

		public void BackupUVs(IEnumerable<int> inUVIDs)
		{
		}

		public void FlushBackupCache()
		{
		}

		public void FlushModifierCache()
		{
		}

		public EdVertex GetBackupVertex(int vertexID)
		{
			return default(EdVertex);
		}

		public Vector3 GetBackupVertexPos(int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector2 GetBackupUVPos(int uvID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public EdLoop GetBackupLoop(int loopID)
		{
			return default(EdLoop);
		}

		public int GetBackupLoopMultiUV(int loopID, int uvChannel)
		{
			return 0;
		}

		public EdEdge GetBackupEdge(int edgeID)
		{
			return default(EdEdge);
		}

		public EdFace GetBackupFace(int faceID)
		{
			return default(EdFace);
		}

		public BoneWeight GetBackupBoneWeight(int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(BoneWeight);
		}

		public void InheritFace(int backupFaceID, int newFaceID)
		{
		}

		public int CreateVertex(Vector3 inVertexPos)
		{
			return 0;
		}

		public int[] CreateVertices(IEnumerable<Vector3> inVertexPoses)
		{
			return null;
		}

		public int[] CreateVertices(int inVerticeCount)
		{
			return null;
		}

		public int CreateUV(Vector2 inUVPos, int inVertexID)
		{
			return 0;
		}

		public int CreateUV(Vector2 inUVPos)
		{
			return 0;
		}

		public int[] CreateUVs(IEnumerable<Vector2> inUVIDs)
		{
			return null;
		}

		public int[] CreateUVs(IEnumerable<Vector2> inUVIDs, IEnumerable<int> inVertexIDs)
		{
			return null;
		}

		public int[] CreateUVs(int inUVCount)
		{
			return null;
		}

		public int CreateEdge(int inVertexID0, int inVertexID1, int reservedEdgeID = -1)
		{
			return 0;
		}

		public int[] CreateEdges(IEnumerable<int> inVertexIDs)
		{
			return null;
		}

		public int CreateHoleInFaceMultiUV(int inFaceID, IEnumerable<int> inVertexIDs, [TupleElementNames(new string[] { "uvChannel", "uvIDs" })] List<ValueTuple<int, List<int>>> inMultiUVIDs)
		{
			return 0;
		}

		public int CreateHoleInFace(int inFaceID, IEnumerable<int> inVertexIDs, IEnumerable<int> inUVIDs, int reservedFaceHoleID = -1)
		{
			return 0;
		}

		public int CreateFaceMultiUV(IEnumerable<int> inVertexIDs, [TupleElementNames(new string[] { "uvChannel", "uvIDs" })] List<ValueTuple<int, List<int>>> inMultiUVIDs, int inReservedFaceID = -1)
		{
			return 0;
		}

		public int CreateFaceMultiUV(IEnumerable<int> inVertexIDs, Dictionary<int, List<int>> inMultiUVIDs, int inReservedFaceID = -1)
		{
			return 0;
		}

		public int[] CreateFacesMultiUV(List<List<int>> inVertexIDses, [TupleElementNames(new string[] { "uvChannel", "uvIDs" })] List<List<ValueTuple<int, List<int>>>> inMultiUVIDses)
		{
			return null;
		}

		public int CreateFace1(IEnumerable<int> inVertexIDs)
		{
			return 0;
		}

		public int CreateFace(IEnumerable<int> inVertexIDs, IEnumerable<int> inUVIDs = null, int inReservedFaceID = -1, IEnumerable<int> inReservedEdgeIDs = null, bool hintPlane = false, PlaneEx inHintPlane = default(PlaneEx))
		{
			return 0;
		}

		public int[] CreateFaces(IEnumerable<IEnumerable<int>> inVertexIDses)
		{
			return null;
		}

		public int[] CreateFaces(List<List<int>> inVertexIDses, List<List<int>> inUVIDses)
		{
			return null;
		}

		public ShelfStage GetShelfStageClear()
		{
			return ShelfStage.Initailize;
		}

		public void SetShelfStageClear(ShelfStage inShelfStage)
		{
		}

		public void InitailizeShelfStageClear(ShelfStage inShelfStage)
		{
		}

		public void SetEdMesh(EdMesh inEdMesh)
		{
		}

		public void SetExecutor(IEdMeshShelfExecutor inShelfExecutor)
		{
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public int FindBackupEdgeID(int vertexID0, int vertexID1)
		{
			return 0;
		}

		public void Clear()
		{
		}

		public void Undo()
		{
		}

		public void Redo()
		{
		}

		public void Execute()
		{
		}

		public void StageClear()
		{
		}

		public void HintUpdate(bool isCreateUpdate)
		{
		}

		private void HintUpdate(EdMeshIDSet meshIDSet, EdBuildHint edBuildHint)
		{
		}

		public void SetLoopUVID(int uvChannel, int inLoopID, int inUVID)
		{
		}

		public void SetLoopUVIDs(int uvChannel, List<int> inLoopIDs, List<int> inUVIDs)
		{
		}

		public void UpdateFaceUnwrap(int uvChannel, IEnumerable<int> inFaceIDs)
		{
		}

		public void KillVertex(int inVertexID)
		{
		}

		public void KillVertices(IEnumerable<int> inVertexIDs)
		{
		}

		public void KillUV(int inUVID)
		{
		}

		public void KillUVs(IEnumerable<int> inUVIDs)
		{
		}

		public void KillEdge(int inEdgeID)
		{
		}

		public void KillOnlyEdge(int inEdgeID)
		{
		}

		public void KillEdges(IEnumerable<int> inEdgeIDs)
		{
		}

		public void KillOnlyEdges(IEnumerable<int> inEdgeIDs)
		{
		}

		public void KillLoop(int loopID)
		{
		}

		public void KillOnlyLoop(int loopID)
		{
		}

		public void KillOnlyHoleInFace(int inFaceHoleID)
		{
		}

		public void KillHoleInFace(int inFaceHoleID)
		{
		}

		public void KillHolesInFace(IEnumerable<int> inFaceHoleIDs)
		{
		}

		public void KillFace(int inFaceID)
		{
		}

		public void KillOnlyFace(int inFaceID)
		{
		}

		public void KillFaces(IEnumerable<int> inFaceIDs)
		{
		}

		public void KillOnlyFaces(IEnumerable<int> inFaceIDs)
		{
		}

		public void KillOnlyFaceHoles(IEnumerable<int> inFaceHoleIDs)
		{
		}

		public void RecordVertex(int inVertexID)
		{
		}

		public void RecordVertices(IEnumerable<int> inVertexIDs)
		{
		}

		public void RecordUV(int inUVID)
		{
		}

		public void RecordUVs(IEnumerable<int> inUVIDs)
		{
		}

		public void RecordLoop(int inLoopID)
		{
		}

		public void RecordLoops(IEnumerable<int> inLoopIDs)
		{
		}

		public void RecordEdge(int inEdgeID)
		{
		}

		public void RecordEdges(IEnumerable<int> inEdgeIDs)
		{
		}

		public void RecordHoleInFace(int inFaceHoleID)
		{
		}

		public void RecordHolesInFace(IEnumerable<int> inFaceHoleIDs)
		{
		}

		public void RecordFace(int inFaceID)
		{
		}

		public void RecordFaces(IEnumerable<int> inFaceIDs)
		{
		}

		public void UpdateRecord()
		{
		}

		public void UpdateModified(EdBuildHint hint)
		{
		}

		public static bool CheckFaces(ref List<int> vertexIDs)
		{
			return false;
		}

		public static bool CheckFaces(ref List<int> vertexIDs, ref List<int> uvIDs)
		{
			return false;
		}

		public static bool CheckFaceMultiUV(ref List<int> vertexIDs, [TupleElementNames(new string[] { "uvChannel", "uvIDs" })] ref List<ValueTuple<int, List<int>>> uvChannelList)
		{
			return false;
		}

		public static bool CheckOnlyFaceMultiUV(ref List<int> vertexIDs, [TupleElementNames(new string[] { "uvChannel", "uvIDs" })] ref List<ValueTuple<int, List<int>>> uvChannelList)
		{
			return false;
		}

		public static List<int> RemoveDuplicate(List<int> elemIDs)
		{
			return null;
		}

		public static List<List<int>> ClearNoAreas(List<List<Vector3>> vertexPoses, List<List<int>> facesVertexIDs)
		{
			return null;
		}

		public static List<int> ClearNoArea(List<Vector3> vertexPoses, List<int> vertexIDs)
		{
			return null;
		}

		public static List<List<int>> SplitFaces(List<int> vertexIDs)
		{
			return null;
		}
	}
}
