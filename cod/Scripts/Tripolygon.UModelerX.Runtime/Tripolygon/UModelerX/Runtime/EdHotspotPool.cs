using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdHotspotPool : EdExtraPool, IExtraPoolType, IExtraPool<EdHotspot>
	{
		[SerializeField]
		private EdHotspot[] faceHotspot;

		public EdHotspot[] FaceHotspot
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

		public void UpdateElement(EdElemHeader header, EdHotspot inFaceHotspot)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdHotspot> inFaceHotspot)
		{
		}

		public override void OnUpdateElements(PartialPool partialPool)
		{
		}

		internal void Deserialize(int id, EdHotspot faceHotspot)
		{
		}

		internal void Deserialize(int id, int faceID, byte uvChannel)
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

		public EdHotspot Get(int id)
		{
			return default(EdHotspot);
		}

		public void Set(int id, EdHotspot EdHotspot)
		{
		}

		public override void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset)
		{
		}

		private void Add(int id, EdElemHeader header, EdHotspot faceUVParam, EdElemOffset elemOffset)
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

		public void SetFaceID(int extraID, int faceID)
		{
		}

		public int GetFaceID(int id)
		{
			return 0;
		}

		public void SetUVChannel(int id, int uvChannel, bool channelEnable)
		{
		}

		public bool GetUVChannel(int id, int uvChannel)
		{
			return false;
		}
	}
}
