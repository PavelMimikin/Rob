using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshCache
	{
		private int[] vertexIsolateIDSortArray;

		private Dictionary<int, List<int>> isolateFaceIDs;

		private int[] faceIsolateIDArray;

		private const int shorterQueueMax = 40;

		private int[] shorterQueue;

		private int shorterQueueCurrent;

		private EdBuildVersion islandCacheHint;

		private EdMesh edMesh;

		private EdBuildVersion buildVersion;

		public AABB bounds;

		public int VertexCacheSize;

		public EdVertexHint[] VertexUpdateHint;

		public List<int> OnlyVertices;

		public int EdgeCacheSize;

		public List<int> OnlyEdges;

		public bool[] SharpEdge;

		public EdEdgeHint[] EdgeUpdateHint;

		public int LoopCacheSize;

		public Vector3[] LoopPositions;

		public Vector3[] LoopNormals;

		public Vector3[] LoopVertexNormal;

		public Vector2[][] LoopUVs;

		public Color[] LoopColors;

		public BoneWeight[] LoopBoneWeights;

		public EdLoopHint[] LoopUpdateHint;

		public int[] LoopUVRadial;

		public int[] UVLoopRadialStart;

		public int FaceCacheSize;

		private PlaneEx[] planes;

		private AABB[] boundBoxes;

		private AABB[] uvBoundBoxes;

		private EdFaceHint[] FaceUpdateHint;

		private int[] triangleIndices;

		private int[] vertexNums;

		private TriangleIndices[] nGonTriangleIndices;

		private bool[] uvPoolEnabled;

		[TupleElementNames(new string[] { "uvChannel", "faceIDs" })]
		private Dictionary<int, ValueTuple<int, List<int>>> uvIslandFaceIDs;

		private List<int>[] uvIslandIDByChannel;

		private int[][] faceUVIslandIDArray;

		public int UVCacheSize;

		private int[] uvIslandIDSortArray;

		private int[] uvFaceIDs;

		private Transform modelerTransform;

		private Transform animationRoot;

		private Transform skinnedMeshRendererRoot;

		private Transform[] bindBones;

		private Matrix4x4[] bindBonesPose;

		private Dictionary<int, int> bindBoneIndices;

		private EdBuildVersion animatedBuildVersion;

		private Vector3[] AnimatedVertexPositions;

		private Bounds animatedBounds;

		public bool CollectAnimatedBounds;

		public bool[] ExtraNormalUpdate;

		public bool[] ExtraHotspotUpdate;

		[Obsolete("안쓰는듯")]
		public Vector3[] FourTimesLoopPositions;

		private bool isUnwrappedFaceCache;

		private EdBuildVersion unwrappedFaceVersion;

		public static bool boneIndexDebug;

		private bool isUpdated;

		private EdBuildVersion uvIsland;

		private static readonly float MaxDistance;

		private EdBuildVersion edBuildVersion;

		private BVHNodeManager vertexNodeManager;

		private BVHNodeManager edgeNodeManager;

		private BVHNodeManager faceNodeManager;

		private BvhBuildHint bvhBuildHint;

		private Stopwatch watch;

		public Vector3 point;

		public EdMesh EdMesh
		{
			get
			{
				return null;
			}
		}

		public AABB Bounds
		{
			get
			{
				return default(AABB);
			}
		}

		public Bounds UnityBounds
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Bounds);
			}
		}

		public TriangleIndices[] NGonTriangleIndices
		{
			get
			{
				return null;
			}
		}

		public int[] TriangleIndices
		{
			get
			{
				return null;
			}
		}

		public int[] VertexNums
		{
			get
			{
				return null;
			}
		}

		[TupleElementNames(new string[] { "uvChannel", "faceIDs" })]
		public Dictionary<int, ValueTuple<int, List<int>>> UVIslandFaceIDs
		{
			get
			{
				return null;
			}
		}

		public List<int>[] UVIslandIDsByChannel
		{
			get
			{
				return null;
			}
		}

		public Bounds AnimatedBounds
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Bounds);
			}
		}

		public int TriangleIndicesLength
		{
			get
			{
				return 0;
			}
		}

		public bool IsUnwrappedFaceCache
		{
			get
			{
				return false;
			}
		}

		public Transform AnimationRoot
		{
			get
			{
				return null;
			}
		}

		public Transform SkinnedMeshRendererRoot
		{
			get
			{
				return null;
			}
		}

		public Transform[] BindBones
		{
			get
			{
				return null;
			}
		}

		public Matrix4x4[] BindBonesPose
		{
			get
			{
				return null;
			}
		}

		public Dictionary<int, int> BindBoneIndices
		{
			get
			{
				return null;
			}
		}

		public bool IsUpdated
		{
			get
			{
				return false;
			}
		}

		public Vector3[] GetAniamtedVertexPositions
		{
			get
			{
				return null;
			}
		}

		public List<BVHNodeManager.BoundVolume> BVS
		{
			get
			{
				return null;
			}
		}

		private void ResetFaceIsolateSortArray()
		{
		}

		public List<int> GetIsolateFaceIDs(int isolateID)
		{
			return null;
		}

		public Dictionary<int, List<int>>.ValueCollection GetAllIsolateFaceGroups()
		{
			return null;
		}

		private void CollectIsolate()
		{
		}

		public int GetIsolateID(int vertexID)
		{
			return 0;
		}

		private void UnionIsolateID(int isolateID, int vertexID1)
		{
		}

		public void UpdateAllIsolate()
		{
		}

		public bool IsUVEnable(int channel)
		{
			return false;
		}

		public EdMeshCache(EdMesh inEdMesh)
		{
		}

		public void Clear()
		{
		}

		public void Initailize()
		{
		}

		public void SetEdMesh(EdMesh inEdMesh)
		{
		}

		public void Clone(EdMeshCache destMeshCache)
		{
		}

		private void CopyArray<T>(T[] source, out T[] dest)
		{
			dest = null;
		}

		private void SyncVertexCachePool()
		{
		}

		private void SyncUVCachePool()
		{
		}

		private void SyncLoopCachePool()
		{
		}

		private void SyncEdgeCachePool()
		{
		}

		private bool CheckFaceCache()
		{
			return false;
		}

		public void SyncFaceCachePool()
		{
		}

		public void SyncAllCachePool()
		{
		}

		public void UpdateAllCache()
		{
		}

		public PlaneEx GetPlane(int id, bool skipUpdate = false)
		{
			return default(PlaneEx);
		}

		public void GetTriangeIndexRange(int id, int index, ref int[] getTriangleIndices, int destIndex)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetTriangeIndexRange(int id, ref int[] getTriangleIndices, int getIndexOffset)
		{
			return 0;
		}

		public AABB GetBoundBox(EdMesh edMesh, int id)
		{
			return default(AABB);
		}

		public AABB GetUVBoundBox(int id, int uvChannel)
		{
			return default(AABB);
		}

		public int GetVertexNum(EdMesh edMesh, int faceID)
		{
			return 0;
		}

		public int GetFaceUVIslandID(int faceID, int uvChannel)
		{
			return 0;
		}

		public IList<int> GetUVIslands(EdMesh edMesh, int islandID)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SortedBoneWeight(int loopID, ref BoneWeight sortedBoneWeight)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void UpdateBoundBox(int faceID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void UpdateUVBoundBox(int faceID, int uvChannel)
		{
		}

		public static void GetTriangulate(EdMesh edMesh, int faceID, out int[] stereoTriangles, out int outTriangleCount)
		{
			stereoTriangles = null;
			outTriangleCount = default(int);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void UpdateFaceTriangle(int faceID)
		{
		}

		public void UpdateAllFaceCachces()
		{
		}

		public void UpdateAllTriangles()
		{
		}

		public void UpdateAllPlanes()
		{
		}

		public void UpdatePlane(int faceID)
		{
		}

		public void UpdatePlane(EdMesh edMesh, int id, PlaneEx hintPlane)
		{
		}

		private int GetProjectionAxis(Vector3 normal)
		{
			return 0;
		}

		private float GetSigned2DArea(Vector3[] vertices, int projectionAxis)
		{
			return 0f;
		}

		private void UpdatePlaneImpl(int id)
		{
		}

		public void ClearBoneIndices()
		{
		}

		public void UpdateBoneIndices(Transform modelerTransform, Transform animationRoot, Transform skinnedMeshRootBone, Transform[] allBonesTransform, UMXTRS[] allBonesPoseTRS)
		{
		}

		private static int GetAutoGenerateSmoothNormalUVChannel(int bitFlag)
		{
			return 0;
		}

		private void UpdateEdgeCache()
		{
		}

		public void UpdatePositionNormalCache()
		{
		}

		private void UpdateUVsCache()
		{
		}

		private void UpdateColorsCache()
		{
		}

		private void UpdateBoneWeightsCache()
		{
		}

		public bool DetectTransformHasChanged(bool hasChangedReset = false)
		{
			return false;
		}

		private bool UpdateAnimatedPositionCache()
		{
			return false;
		}

		public void MeshCacheBuild()
		{
		}

		private void ExtraBuild()
		{
		}

		private void ResetUVSortArray()
		{
		}

		private void CollectUVIslands()
		{
		}

		public int GetUVsUVIslandID(int uvID)
		{
			return 0;
		}

		private void UnionUVsUVIslandID(int uvID0IsalndID, int uvID1)
		{
		}

		public void UpdateAllUVIslandNew()
		{
		}

		public bool PickFaceID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int faceID)
		{
			faceID = default(int);
			return false;
		}

		public void CollectHitFaceIDs(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out List<int> hitElements)
		{
			hitElements = null;
		}

		public ValueTuple<float, int> GetPickFaceDistance(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect)
		{
			return default(ValueTuple<float, int>);
		}

		public bool PickEdgeID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int edgeID)
		{
			edgeID = default(int);
			return false;
		}

		private float CalculateScreenPointToEdgeDistance(Camera sceneCamera, Transform tm, int edgeID, Vector3 rayScreenPosition)
		{
			return 0f;
		}

		public bool PickVertexID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int vertexID)
		{
			vertexID = default(int);
			return false;
		}

		private float CalculateScreenPointToPointDistance(Camera sceneCamera, Transform tm, int vertexID, Vector3 rayScreenPosition)
		{
			return 0f;
		}

		private ValueTuple<float, int> RaycastRecur(Camera sceneCamera, Transform tm, BVHNodeManager nodeManager, int node, Ray ray, float maxDistance, bool cameraBasedSelect, bool backfaceSelect, int hitElementID)
		{
			return default(ValueTuple<float, int>);
		}

		private void RaycastRecurAll(Camera sceneCamera, Transform tm, BVHNodeManager nodeManager, int node, Ray ray, float maxDistance, bool cameraBasedSelect, bool backfaceSelect, ref List<int> hitElements)
		{
		}

		private float Intersect(Camera sceneCamera, Transform tm, BVHNodeManager nodeManager, Ray ray, float maxDistance, bool cameraBasedSelect, bool backfaceSelect, int elementID)
		{
			return 0f;
		}

		public void BuildBVH(EdMesh edMesh)
		{
		}

		public void SetDirty(BvhBuildHint hint)
		{
		}

		public void ModifyFaceBVH(List<int> faceIDs)
		{
		}

		public void Refitting()
		{
		}

		public void AddFaceBVH(int faceID)
		{
		}

		public void KillFaceBVH(int faceID)
		{
		}

		public bool NeedUpdateCache()
		{
			return false;
		}

		public void UpdateCache(EdBuildHint hint = EdBuildHint.None)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void MarkHintVerticesLoops(List<int> vertexIDs, EdLoopHint loopHint)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void MarkHintFace(int id, EdFaceHint invalidFlags = EdFaceHint.All)
		{
		}

		public void MarkHintFaces(HashSet<int> faceIDs, EdFaceHint faceHint)
		{
		}

		public void MarkHintFaces(List<EdElemHeader> faceIDs)
		{
		}

		public void MarkHintLoops(List<EdElemHeader> loopIDs)
		{
		}

		public void MarkHintLoops(int[] loopIDs, EdLoopHint markHint = EdLoopHint.All)
		{
		}

		public void MarkHintLoops(List<int> loopIDs, EdLoopHint markHint = EdLoopHint.All)
		{
		}

		public void MarkHintLoops(HashSet<int> loopIDs, EdLoopHint markHint = EdLoopHint.All)
		{
		}

		public void MarkHintLoop(int loopID, EdLoopHint markHint)
		{
		}

		public void MarkHintEdge(int edgeID, EdEdgeHint markHint)
		{
		}

		public void MarkHintVertex(int vertexID, EdVertexHint markHint)
		{
		}

		public static void BuiltHintToElementHint(EdBuildHint edBuildHint, out EdVertexHint vertexHint, out EdLoopHint loopHint, out EdEdgeHint edgeHint, out EdFaceHint faceHint)
		{
			vertexHint = default(EdVertexHint);
			loopHint = default(EdLoopHint);
			edgeHint = default(EdEdgeHint);
			faceHint = default(EdFaceHint);
		}

		public void MarkAllFaceHints(EdFaceHint faceHint)
		{
		}

		public void MarkAllHints(EdBuildHint edBuildHint)
		{
		}

		public void MarkAllHintsAll()
		{
		}

		public void MarkUpdateByFace(int faceID, EdVertexHint markVertexHint = EdVertexHint.All, EdLoopHint markLoopHint = EdLoopHint.All, EdEdgeHint edEdgeHint = EdEdgeHint.All)
		{
		}

		public int GetTriangleCount(EdMesh edMesh, int id)
		{
			return 0;
		}

		public void InvalidateAllFaceCache()
		{
		}

		public void InvalidateAllCache()
		{
		}
	}
}
