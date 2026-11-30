using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdEdgePool : EdElemPool
	{
		[SerializeField]
		private EdEdge[] edges;

		public EdEdge[] Edges
		{
			get
			{
				return null;
			}
		}

		protected override int ArrayOldCapacity
		{
			get
			{
				return 0;
			}
		}

		public void Clone(EdEdgePool destPool)
		{
		}

		public void Copy(EdEdgePool destPool)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdEdge> inEdges)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public EdEdge Get(int id)
		{
			return default(EdEdge);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref EdEdge GetRef(int id)
		{
			throw null;
		}

		public override void Empty()
		{
		}

		public void Join(EdEdgePool pool, EdElemOffset elemOffset)
		{
		}

		public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		internal void Deserialize(int id, int v0, int v1, int loop, int v0DLPrevEdge, int v0DLNextEdge, int v1DLPrevEdge, int v1DLNextEdge, EEdRenderableFlag eEdRenderableFlag)
		{
		}

		public void Add(int id, EdElemHeader header, EdEdge edge, EdElemOffset elemOffset)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public bool CheckRenderableFlag(int id, EEdRenderableFlag flag)
		{
			return false;
		}

		public bool IsUVSeam()
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetV0ID(int id, int v0ID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetV0ID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetV1ID(int id, int v1ID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetV1ID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetLoopID(int id, int loopID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetLoopID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetV0DLPrevEdgeID(int id, int v0DLPrevEdgeID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetV0DLPrevEdgeID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetV0DLNextEdgeID(int id, int v0DLNextEdgeID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetV0DLNextEdgeID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetV1DLPrevEdgeID(int id, int v1DLPrevEdgeID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetV1DLPrevEdgeID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetV1DLNextEdgeID(int id, int v1DLNextEdgeID)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetV1DLNextEdgeID(int id)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public EEdRenderableFlag GetRenderableFlags(int id)
		{
			return EEdRenderableFlag.None;
		}
	}
}
