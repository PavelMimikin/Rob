using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMeshPartialBackup : ISerializationCallbackReceiver
	{
		[SerializeField]
		public EdMesh edMesh;

		[SerializeField]
		public EdMeshPartialBackupPool<EdVertex> VertexPartialPool;

		[SerializeField]
		public EdMeshPartialBackupPool<EdEdge> EdgePartialPool;

		[SerializeField]
		public EdMeshPartialBackupPool<EdLoop> LoopPartialPool;

		[SerializeField]
		public EdMeshPartialBackupPool<EdFace> FacePartialPool;

		[SerializeField]
		public EdMeshPartialBackupPool<EdFaceHole> FaceHolePartialPool;

		[SerializeField]
		public EdMeshPartialBackupPool<EdUV> UVPartialPool;

		[SerializeField]
		public List<Vector3> Positions;

		[SerializeField]
		public List<BoneWeight> BoneWeights;

		[SerializeField]
		public List<Color> Colors;

		public List<Vector2> UVCoords;

		[SerializeField]
		public List<PlaneEx> FacePlanes;

		[SerializeField]
		public List<AABB> FaceBoundBox;

		[SerializeField]
		public List<int> FaceVertexNum;

		[SerializeReference]
		public List<IExtraPoolBackup> ExtraPartialPool;

		public Dictionary<EdElemPool, IExtraPoolBackup> ExtraPartialPoolDictionary;

		public int VertexSize;

		public int EdgeSize;

		public int LoopSize;

		public int FaceSize;

		public int FaceHoleSize;

		public int UVSize;

		public void Clear()
		{
		}

		public EdMeshPartialBackup(EdMesh edMesh)
		{
		}

		public virtual void AddVertex(int vertexID, EdMesh edMesh)
		{
		}

		public virtual void AddEdge(int edgeID, EdMesh edMesh)
		{
		}

		public virtual void AddLoop(int loopID, EdMesh edMesh)
		{
		}

		public virtual void AddFace(int faceID, EdMesh edMesh)
		{
		}

		public virtual void AddFaceHole(int faceHoleID, EdMesh edMesh)
		{
		}

		public virtual void AddUV(int uvID, EdMesh edMesh)
		{
		}

		public void Backup()
		{
		}

		public void Restore(EdMesh edMesh)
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

		protected void SaveLoop(int inLoopID, EdMesh edMesh)
		{
		}

		public void SaveUV(int inUVID, EdMesh edMesh)
		{
		}

		internal BoneWeight GetVertexBoneWeight(int inVertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(BoneWeight);
		}

		public void UpdateModified(EdMesh edMesh, EdBuildHint hint)
		{
		}

		public bool ResetCapaticy(EdMesh edMesh)
		{
			return false;
		}

		public void RecordArrayCapacity(EdMesh edMesh)
		{
		}

		public void SaveShelfVertex(int vertexID, EdMesh edMesh)
		{
		}

		public void SaveShelfEdge(int edgeID, EdMesh edMesh)
		{
		}

		public void SaveShelfFace(int inFaceID, EdMesh edMesh)
		{
		}

		public void SaveShelfFaceHole(int inFaceHoleID, EdMesh edMesh)
		{
		}

		protected void SaveShelfLoop(int inLoopID, EdMesh edMesh)
		{
		}

		public void SaveShelfUV(int inUVID, EdMesh edMesh)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref EdVertex GetVertex(int vertexID)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref EdLoop GetLoop(int loopID)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref EdEdge GetEdge(int edgeID)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref EdFace GetFace(int faceID)
		{
			throw null;
		}

		internal int FaceGetSmoothingMask(int v)
		{
			return 0;
		}

		internal int FaceGetMatID(int v)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal PlaneEx FaceGetPlane(int faceID)
		{
			return default(PlaneEx);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal AABB FaceGetBoundBox(int faceID)
		{
			return default(AABB);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int FaceGetVertexNum(int faceID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref EdFaceHole GetFaceHole(int faceHoleID)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ref EdUV GetUV(int uvID)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int VertexGetEdgeID(int vertexID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Vector3 VertexGetPos(int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Color VertexGetColor(int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal BoneWeight VertexGetBoneWeight(int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(BoneWeight);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetVertexID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetEdgeID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetFaceID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetFaceHoleID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetUVID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetRadialPrevID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetRadialNextID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetLoopPrevID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int LoopGetLoopNextID(int loopID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int EdgeGetLoopID(int edgeID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int EdgeGetV0ID(int edgeID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int EdgeGetV1ID(int edgeID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int EdgeGetV0DLNextEdgeID(int edgeID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int EdgeGetV1DLNextEdgeID(int edgeID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int EdgeGetV0DLPrevEdgeID(int edgeID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int EdgeGetV1DLPrevEdgeID(int edgeID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int FaceGetEntryHoleID(int faceID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal bool FaceGetUnwrapFlag(int faceID)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int FaceGetEntryLoopID(int faceID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int FaceHoleGetEntryLoopID(int faceHoleID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int FaceHoleGetFaceID(int faceHoleID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int FaceHoleGetNextHoleID(int faceHoleID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int FaceHoleGetPrevHoleID(int faceHoleID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal int UVGetVertexID(int uvID)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Vector2 UVGetUV(int uvID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
