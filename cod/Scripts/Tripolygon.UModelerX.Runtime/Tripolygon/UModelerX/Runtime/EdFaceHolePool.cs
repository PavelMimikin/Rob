using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdFaceHolePool : EdElemPool
	{
		[SerializeField]
		private EdFaceHole[] faceHoles;

		public EdFaceHole[] FaceHoles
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

		public void Clone(EdFaceHolePool destPool)
		{
		}

		public void Copy(EdFaceHolePool destPool)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdFaceHole> inFaceHole)
		{
		}

		public void Deserialize(int id, int faceID, int entryLoopID, int nextHoleID, int prevHoleID)
		{
		}

		public override void Empty()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public EdFaceHole Get(int id)
		{
			return default(EdFaceHole);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref EdFaceHole GetRef(int id)
		{
			throw null;
		}

		public void Join(EdFaceHolePool pool, EdElemOffset elemOffset)
		{
		}

		public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		private void Add(int id, EdElemHeader header, EdFaceHole faceHole, EdElemOffset elemOffset)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public void SetFaceID(int id, int faceID)
		{
		}

		public int GetFaceID(int id)
		{
			return 0;
		}

		public void SetEntryLoopID(int id, int entryLoopID)
		{
		}

		public int GetEntryLoopID(int id)
		{
			return 0;
		}

		public void SetNextHoleID(int id, int holeID)
		{
		}

		public int GetNextHoleID(int id)
		{
			return 0;
		}

		public void SetPrevHoleID(int id, int holeID)
		{
		}

		public int GetPrevHoleID(int id)
		{
			return 0;
		}
	}
}
