using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdEdgeFlagPool : EdExtraPool, IExtraPoolType, IExtraPool<EdEdgeFlag>
	{
		[SerializeField]
		private EdEdgeFlag[] edgeFlags;

		public EdEdgeFlag[] EdgeFlags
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

		public Type GetPrimaryElemPoolType()
		{
			return null;
		}

		public Type GetElemType()
		{
			return null;
		}

		public override void CloneExtraPool(EdExtraPool destPool)
		{
		}

		public override void CopyExtraPool(EdExtraPool destPool)
		{
		}

		public void UpdateElement(EdElemHeader header, EdEdgeFlag data)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdEdgeFlag> data)
		{
		}

		public override void OnUpdateElements(PartialPool partialPool)
		{
		}

		internal void Deserialize(int id, int edgeID, EdgeFlag edgeSeamFlag)
		{
		}

		protected override int GetKeyID(int extraID)
		{
			return 0;
		}

		protected override void OnSetKeyID(int extraID, int keyID)
		{
		}

		public override void Empty()
		{
		}

		public EdEdgeFlag Get(int id)
		{
			return default(EdEdgeFlag);
		}

		public override void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset)
		{
		}

		private void Add(int id, EdElemHeader header, EdEdgeFlag edgeSeam, EdElemOffset elemOffset)
		{
		}

		public override void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public override void RemapIDs(EdElemPoolIDMapper idMapper)
		{
		}

		protected override void OnAllocHeap(int size, bool keepData)
		{
		}

		public void SetEdgeID(int extraID, int edgeID)
		{
		}

		public int GetEdgeID(int id)
		{
			return 0;
		}

		public void SetFlag(int id, EdgeFlag flag)
		{
		}

		public void MarkFlag(int id, EdgeFlag flag)
		{
		}

		public void UnmarkFlag(int id, EdgeFlag flag)
		{
		}

		public EdgeFlag GetFlag(int id)
		{
			return EdgeFlag.None;
		}

		public bool CheckFlag(int id, EdgeFlag flag)
		{
			return false;
		}
	}
}
