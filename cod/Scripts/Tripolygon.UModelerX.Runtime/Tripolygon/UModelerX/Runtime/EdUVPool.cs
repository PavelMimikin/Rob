using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdUVPool : EdElemPool
	{
		[SerializeField]
		private EdUV[] edUVs;

		[SerializeField]
		private Vector2[] uvs;

		protected override int ArrayOldCapacity
		{
			get
			{
				return 0;
			}
		}

		public EdUV[] EdUVs
		{
			get
			{
				return null;
			}
		}

		public Vector2[] UVs
		{
			get
			{
				return null;
			}
		}

		public void Clone(EdUVPool destPool)
		{
		}

		public void Copy(EdUVPool destPool)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdUV> inUVs, List<Vector2> inUVCoords)
		{
		}

		internal void Deserialize(int id, int vertexID, Vector2 uv)
		{
		}

		public ref EdUV Get(int id)
		{
			throw null;
		}

		public override void Empty()
		{
		}

		public void Join(EdUVPool pool, EdElemOffset elemOffset)
		{
		}

		public void ClearUnusedUV(EdVertexPool vertexPool)
		{
		}

		public void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		public void Add(int id, EdElemHeader header, EdUV rawUV, Vector2 uv, EdElemOffset elemOffset)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public void SetUV(int id, Vector2 uv)
		{
		}

		public Vector2 GetUV(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void SetVertexID(int id, int vertexID)
		{
		}

		public void ClearVertexID(int id)
		{
		}

		public int GetVertexID(int id)
		{
			return 0;
		}
	}
}
