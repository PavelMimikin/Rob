using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdFacePool : EdElemPool
	{
		[SerializeField]
		private EdFace[] faces;

		public const int stereoTriangles = 6;

		public const int NotUnwrapped = -1;

		public const int SmoothingGroupMax = 32;

		private HashSet<int>[] smoothingGroupList;

		protected override int ArrayOldCapacity
		{
			get
			{
				return 0;
			}
		}

		public EdFace[] Faces
		{
			get
			{
				return null;
			}
		}

		public void Clone(EdFacePool destPool)
		{
		}

		public void Copy(EdFacePool destPool)
		{
		}

		public void UpdateElement(EdMesh edMesh, List<EdElemHeader> headers, List<EdFace> inFaces)
		{
		}

		public bool UpdateUVChecker(EdMesh edMesh)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void UpdateUnwrappedUV0(EdMesh mesh, int id)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void UpdateUnwrapped(EdMesh mesh, int id, int uvChannel, byte channelAdd)
		{
		}

		public void UpdateUnwrappedChannel(EdMesh mesh)
		{
		}

		public void UpdateUnwrappedChannel(EdMesh mesh, int faceID)
		{
		}

		public void UpdateUnwrappedChannel(EdMesh mesh, List<int> faceIDs)
		{
		}

		public void UpdateUnwrappedChannel(EdMesh mesh, int[] faceIDs)
		{
		}

		internal void Deserialize(int id, int entryLoop, int entryHole, EEdRenderableFlag renderableFlag, int smoothingMask, int matID)
		{
		}

		public override void Empty()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public EdFace Get(int id)
		{
			return default(EdFace);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref EdFace GetRef(int id)
		{
			throw null;
		}

		public void Join(EdFacePool pool, EdElemOffset elemOffset, Dictionary<int, int> materialOffset)
		{
		}

		public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		public Dictionary<int, int> RemapMatIDs(Dictionary<int, int> remapperIDs)
		{
			return null;
		}

		public void Add(int id, EdElemHeader header, EdFace face, EdElemOffset elemOffset, int materialID)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public override void OnAfterDeserialize()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetEntryLoopID(int id, int entryLoopID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetEntryLoopID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetEntryHoleID(int id, int entryHoleID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetEntryHoleID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetUnwrapFlag(int id, bool bUnwrap)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("멀티UV 이전 코드")]
		public bool GetUnwrapFlag(int id)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetUnwrapChannel(int id, bool unwrapped, int uvChannelIndex)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetUnwrapChannel(int id, byte unwrappdChannel)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public byte GetUnwrapChannel(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool GetUnwrappedChannel(int id, int uvChannelIndex)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetMatID(int id, int matID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetMatID(int id)
		{
			return 0;
		}

		public int GetSmoothingMask(int id)
		{
			return 0;
		}

		public void SetSmoothingGroupFacesList(ref List<List<int>> smoothingGroup, ref List<HashSet<int>> notSmoothingFaces)
		{
		}

		private int GetEmptyMask(int layerMask)
		{
			return 0;
		}

		private int LayerIndexToMask(int layerIndex)
		{
			return 0;
		}

		public void SetSmoothingGroup(int id, int smoothingMask)
		{
		}

		public void MarkSmoothingGroup(int id, int layerIndex)
		{
		}

		public void UnmarkSmoothingGroup(int id, int layerIndex)
		{
		}

		public bool IsSmoothingGroup(int id, int layerIndex)
		{
			return false;
		}

		public HashSet<int> GetSmoothingGroupFaces(int smoothingGroupID)
		{
			return null;
		}

		public void UpdateSmoothingGroupAll()
		{
		}

		public void UpdateSmoothingGroup(int faceID)
		{
		}

		public void SetFaceSmoothingGroup()
		{
		}
	}
}
