using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class EdElemPool
	{
		[SerializeField]
		protected int arrayValidSize;

		[SerializeField]
		protected int revivalCount;

		[SerializeField]
		protected EdElemHeader[] headers;

		[SerializeField]
		private EdPoolStack deadElemStack;

		internal EdElemHeader[] Headers
		{
			get
			{
				return null;
			}
		}

		public int ArrayCapacity
		{
			get
			{
				return 0;
			}
		}

		protected EdPoolStack DeadElemStack
		{
			get
			{
				return null;
			}
		}

		protected abstract int ArrayOldCapacity { get; }

		public EdElemPool()
		{
		}

		public int IssueID()
		{
			return 0;
		}

		public ref EdElemHeader GetElemHeaderRef(int id)
		{
			throw null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsValid(int id)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal bool IsAlive(int id)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected int GetArrayCapacity()
		{
			return 0;
		}

		public void Clone(EdElemPool destPool)
		{
		}

		public void Copy(EdElemPool destPool)
		{
		}

		public virtual void Empty()
		{
		}

		public int GetAliveElemCount()
		{
			return 0;
		}

		public int GetArrayLastIndex()
		{
			return 0;
		}

		public void Revive(int id)
		{
		}

		public void Kill(int id)
		{
		}

		public bool IsUsed()
		{
			return false;
		}

		protected void SetNewSize()
		{
		}

		protected void Initialize(int capacity = 0)
		{
		}

		protected int FindDeadElemID()
		{
			return 0;
		}

		public void SetArrayValidSize(int size)
		{
		}

		public void ResetArrayLastIndex()
		{
		}

		public void AllocHeap(int size, bool keepData = true)
		{
		}

		public void AddCapaticy(int addCapacity, bool keepData = true)
		{
		}

		protected virtual void OnAllocHeap(int size, bool keepData)
		{
		}

		internal T[] AllocArray<T>(T[] array, int size, bool keepData) where T : struct
		{
			return null;
		}

		protected int GetNewSize()
		{
			return 0;
		}

		protected void InitHeader(int id, bool alive)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool HasValidDeadStackEntry(int id)
		{
			return false;
		}

		public void UpdateElementHeader(EdElemHeader header)
		{
		}

		public void UpdateElementHeaders(List<EdElemHeader> headers)
		{
		}

		public virtual void OnAfterDeserialize()
		{
		}

		public int[] CreateOffsetBufferByDeadElems()
		{
			return null;
		}

		protected void ClearAndReduceSize(int reducedSize)
		{
		}
	}
}
