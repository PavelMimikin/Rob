using System;
using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime.DataPackV1;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdCustomNormalPool : EdExtraPool, IExtraPoolType, IExtraPool<EdCustomNormal>
	{
		[SerializeField]
		private EdCustomNormal[] customNormals;

		public EdCustomNormal[] CustomNormals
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

		public void UpdateElement(EdElemHeader header, EdCustomNormal inCustomNormal)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdCustomNormal> inCustomNormals)
		{
		}

		public override void OnUpdateElements(PartialPool partialPool)
		{
		}

		internal void Deserialize(int id, int loopID, Quaternion customNormal)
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

		public EdCustomNormal Get(int id)
		{
			return default(EdCustomNormal);
		}

		public override void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset)
		{
		}

		private void Add(int id, EdElemHeader header, EdCustomNormal faceNormal, EdElemOffset elemOffset)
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

		public void SetLoopID(int extraID, int loopID)
		{
		}

		public int GetLoopID(int id)
		{
			return 0;
		}

		public void SetNormalRotation(int id, Quaternion customNormal)
		{
		}

		public Quaternion GetNormalRotation(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}
	}
}
