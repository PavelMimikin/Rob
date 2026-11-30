using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdNormalPool : EdElemPool
	{
		[SerializeField]
		private EdNormal[] edNormals;

		[SerializeField]
		private Quaternion[] normals;

		private Dictionary<int, int> cacheLoopIndices;

		protected override int ArrayOldCapacity
		{
			get
			{
				return 0;
			}
		}

		public EdNormal[] EdNormals
		{
			get
			{
				return null;
			}
		}

		public Quaternion[] Normals
		{
			get
			{
				return null;
			}
		}

		public void Clone(EdNormalPool destPool)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdNormal> inNormals, Quaternion uv)
		{
		}

		public EdNormal Get(int id)
		{
			return default(EdNormal);
		}

		public override void Empty()
		{
		}

		public void Join(EdNormalPool pool, EdElemOffset elemOffset)
		{
		}

		public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		public void Add(int id, EdElemHeader header, EdNormal rawNormal, Quaternion uv, EdElemOffset elemOffset)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public void SetNormal(int id, Quaternion uv)
		{
		}

		public Quaternion GetNormal(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}

		public void SetLoopID(int id, int loopID)
		{
		}

		public int GetLoopID(int id)
		{
			return 0;
		}
	}
}
