using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdFaceUVParamPool : EdExtraPool, IExtraPoolType, IExtraPool<EdFaceUVParam>
	{
		[SerializeField]
		private EdFaceUVParam[] faceUVParams;

		public EdFaceUVParam[] FaceUVParams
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

		public void UpdateElement(EdElemHeader header, EdFaceUVParam inFaceUVParam)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdFaceUVParam> inFaceUVParam)
		{
		}

		public override void OnUpdateElements(PartialPool partialPool)
		{
		}

		internal void Deserialize(int id, EdFaceUVParam faceUVParam)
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

		public EdFaceUVParam Get(int id)
		{
			return default(EdFaceUVParam);
		}

		public void Set(int id, EdFaceUVParam edFaceUVParam)
		{
		}

		public override void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset)
		{
		}

		private void Add(int id, EdElemHeader header, EdFaceUVParam faceUVParam, EdElemOffset elemOffset)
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

		public int FindChannel(int id, int uvChannel)
		{
			return 0;
		}

		public void SetFaceID(int extraID, int faceID)
		{
		}

		public int GetFaceID(int id)
		{
			return 0;
		}

		public void SetUVParam(int id, FaceUVParam faceUVParam)
		{
		}

		public FaceUVParam? GetUVParam(int id, int uvChannel)
		{
			return null;
		}
	}
}
