using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMesh : ScriptableObject, ISerializationCallbackReceiver
	{
		public byte autoHotspotUVChannel;

		public UModelerXHotspot autoHotspot;

		[SerializeField]
		private EdVertexPool vertexPool;

		[SerializeField]
		private EdEdgePool edgePool;

		[SerializeField]
		private EdLoopPool loopPool;

		[SerializeField]
		private EdFacePool facePool;

		[SerializeField]
		private EdFaceHolePool faceHolePool;

		[SerializeField]
		private EdUVPool uvPool;

		[SerializeReference]
		private List<EdExtraPool> extraPools;

		private Dictionary<Type, List<EdExtraPool>> extraPoolsDictionaryByPrimaryPool;

		[SerializeField]
		private EdNormalPool normalPool;

		[SerializeField]
		private EdBuildVersion buildVersion;

		public bool IsRiggingMesh;

		public int AutoGenerateSmoothNormalToUVChannel;

		public byte AutoGenerateSmoothNormalVectorType;

		private EdMeshCache meshCache;

		private AABB boundBox;

		private bool boundBoxCacheInvalidation;

		private List<int> createFacesEdgeIDs;

		public EdVertexPool VertexPool
		{
			get
			{
				return null;
			}
		}

		public EdEdgePool EdgePool
		{
			get
			{
				return null;
			}
		}

		public EdLoopPool LoopPool
		{
			get
			{
				return null;
			}
		}

		public EdFacePool FacePool
		{
			get
			{
				return null;
			}
		}

		public EdFaceHolePool FaceHolePool
		{
			get
			{
				return null;
			}
		}

		public EdNormalPool NormalPool
		{
			get
			{
				return null;
			}
		}

		public EdUVPool UVPool
		{
			get
			{
				return null;
			}
		}

		public List<EdExtraPool> ExtraPools
		{
			get
			{
				return null;
			}
		}

		public ref EdBuildVersion BuildVersion
		{
			get
			{
				throw null;
			}
		}

		public EdMeshIteratorCache EdMeshIteratorCache { get; private set; }

		public EdMeshCache MeshCache
		{
			get
			{
				return null;
			}
		}

		public bool AllowsBuildingAdjacency { get; set; }

		public AABB BoundBox
		{
			get
			{
				return default(AABB);
			}
		}

		public void ExtraPoolsClear()
		{
		}

		public T GetExtraPool<T>(bool allowCreate = true) where T : EdExtraPool
		{
			return null;
		}

		public EdExtraPool GetExtraPool(Type poolType, bool allowCreate = true)
		{
			return null;
		}

		public void RemoveExtraPool<T>() where T : EdExtraPool
		{
		}

		public void ExtraPoolsRemap(EdElemPoolIDMapper idMapper)
		{
		}

		private void AddExtraPoolDictionary(EdExtraPool extraPool)
		{
		}

		public void KillFaceExtraPool(int faceID)
		{
		}

		public void KillFaceHoleExtraPool(int faceHoleID)
		{
		}

		public void KillEdgeExtraPool(int edgeID)
		{
		}

		public void KillLoopExtraPool(int loopID)
		{
		}

		public void KillVertexExtraPool(int vertexID)
		{
		}

		public void KillUVExtraPool(int uvID)
		{
		}

		private void OnAfterDeserializeExtraPools()
		{
		}

		public bool NeedMeshCacheBuild()
		{
			return false;
		}

		public void MeshCacheBuild()
		{
		}

		private void Awake()
		{
		}

		internal void ResetArrayLastIndex()
		{
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public bool IsUsed()
		{
			return false;
		}

		private void CalculateBoundBox()
		{
		}

		public EdMesh Clone(EdMesh destMesh, bool copyVersion = false, bool copyCache = false, bool disableUpdateCache = false)
		{
			return null;
		}

		public EdMesh Copy(EdMesh destMesh)
		{
			return null;
		}

		public void Join(EdMesh edMesh, Dictionary<int, int> materialOffset, Matrix4x4 transform)
		{
		}

		public void ClearDead(bool disableUpdateCache = false)
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void AddHint(EdBuildHint inHint)
		{
		}

		public void Empty()
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public void Restore(PartialEdMesh particalEdMesh)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		public void BuildAdjacency()
		{
		}

		public void EnableColors()
		{
		}

		public void DisableColors()
		{
		}

		public bool IsColorsEnabled()
		{
			return false;
		}

		public void EnableBoneWeights()
		{
		}

		public void DisableBoneWeights()
		{
		}

		public void ClearBoneWeights()
		{
		}

		public bool IsBoneWeightsDataEnabled()
		{
			return false;
		}

		public bool IsBoneWeightsEnabled()
		{
			return false;
		}

		public bool IsRiggingMeshEnabled()
		{
			return false;
		}

		public void Recovery()
		{
		}

		public int CreateVertex(Vector3 pos)
		{
			return 0;
		}

		public int[] CreateVertices(Vector3[] pos)
		{
			return null;
		}

		public int CreateUV(Vector2 uv, int id)
		{
			return 0;
		}

		public int[] CreateUVs(Vector2[] uvs)
		{
			return null;
		}

		public int FindEdgeID(int v0ID, int v1ID)
		{
			return 0;
		}

		public int CreateEdge(int v0ID, int v1ID, int id, out bool outNewEdgeFlag)
		{
			outNewEdgeFlag = default(bool);
			return 0;
		}

		public int CreateLoop(int vertexID, int uvID, int edgeID, int faceID, int faceHoleID, int id)
		{
			return 0;
		}

		private int CreateEdgeForFaceOrHoleCreation(int v0ID, int v1ID, int edgeID, int indexInLoopEdgeIDs, int[] outLoopEdgeIDs, List<int> outNewEdgeIDs)
		{
			return 0;
		}

		public int CreateFace(int[] vertexIDs, int[] uvIDs)
		{
			return 0;
		}

		public void SetFaceUVs(int faceID, int channelIndex, List<int> uvIDs)
		{
		}

		public int CreateFace(List<int> vertexIDs, List<int> uvIDs)
		{
			return 0;
		}

		public int CreateFace(int[] vertexIDs, int[] uvIDs, int faceID, ReservedEdgeLoopIDs reservedIDs, out List<int> outNewEdgeIDs, out int[] outLoopEdgeIDs)
		{
			outNewEdgeIDs = null;
			outLoopEdgeIDs = null;
			return 0;
		}

		public int CreateFace(List<int> vertexIDs, List<int> uvIDs, List<int> edgeIDs, int faceID, List<int> reservedLoopIDs)
		{
			return 0;
		}

		public int CreateFace(int[] vertexIDs, int[] uvIDs, int[] edgeIDs, int faceID, int[] reservedLoopIDs)
		{
			return 0;
		}

		public int CreateFaceHole(int[] vertexIDs, int[] uvIDs, int holeID, int faceID, ReservedEdgeLoopIDs reservedIDs, out List<int> outNewEdgeIDs, out int[] outLoopEdgeIDs)
		{
			outNewEdgeIDs = null;
			outLoopEdgeIDs = null;
			return 0;
		}

		public int CreateFaceHole(int[] vertexIDs, int[] uvIDs, int holeID, int faceID)
		{
			return 0;
		}

		private int CreateFaceHole(int[] vertexIDs, int[] uvIDs, int holeID, int faceID, int[] reservedLoopIDs)
		{
			return 0;
		}

		public void SetFaceHoleUVs(int faceHoleID, int channelIndex, List<int> uvIDs)
		{
		}

		private int[] CreateUVs(int[] vertexIDs)
		{
			return null;
		}

		private int[] CreateNullUVs(int[] vertexIDs)
		{
			return null;
		}

		public EdVertex GetVertex(int id)
		{
			return default(EdVertex);
		}

		public EdEdge GetEdge(int id)
		{
			return default(EdEdge);
		}

		public EdLoop GetLoop(int id)
		{
			return default(EdLoop);
		}

		public EdFace GetFace(int id)
		{
			return default(EdFace);
		}

		public EdFaceHole GetFaceHole(int id)
		{
			return default(EdFaceHole);
		}

		public ref EdUV GetUV(int id)
		{
			throw null;
		}

		public void KillVertex(int id)
		{
		}

		public void KillEdge(int id)
		{
		}

		public void KillLoop(int id)
		{
		}

		public void KillFace(int id)
		{
		}

		public void KillFaceHole(int id)
		{
		}

		public void KillUV(int id)
		{
		}

		public void SetColor(int vID, Color color)
		{
		}

		public void SetBoneWeight(int vID, BoneWeight boneWeight)
		{
		}

		public bool CheckAllDegenerateTriangles()
		{
			return false;
		}

		public void InvalidateCache()
		{
		}

		public void MarkAllHints()
		{
		}

		public void InvalidateCacheObsolete()
		{
		}

		public void UpdateAllLoopPosNormalUVs(EdBuildHint edBuildHint = EdBuildHint.Positions | EdBuildHint.UVs)
		{
		}

		public void BuildBVH()
		{
		}

		public void ModifyVertexBVH()
		{
		}

		public void ModifyEdgeBVH()
		{
		}

		public void ModifyFaceBVH(List<int> faceIDs)
		{
		}

		public void AddFaceBVH(int faceID)
		{
		}

		public void AddFaceBVH(List<int> faceIDs)
		{
		}

		public void KillFaceBVH(int faceID)
		{
		}

		public void KillFacesBVH(List<int> faceIDs)
		{
		}

		public void Refitting()
		{
		}

		public bool PickFaceID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int faceID)
		{
			faceID = default(int);
			return false;
		}

		public bool PickEdgeID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int edgeID)
		{
			edgeID = default(int);
			return false;
		}

		public bool PickVertexID(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out int vertexID)
		{
			vertexID = default(int);
			return false;
		}

		public ValueTuple<float, int> GetPickedFaceDistance(Camera sceneCamera, Transform tm, Ray ray, bool cameraBasedSelect, bool backfaceSelect)
		{
			return default(ValueTuple<float, int>);
		}
	}
}
