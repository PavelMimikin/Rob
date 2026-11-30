using System;
using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime.DataPackV1;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdFaceColorPool : EdExtraPool, IExtraPoolType, IExtraPool<EdFaceColor>
	{
		[SerializeField]
		private EdFaceColor[] faceColors;

		public EdFaceColor[] FaceColors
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

		public void UpdateElement(EdElemHeader header, EdFaceColor inFaceColor)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdFaceColor> inFaceColors)
		{
		}

		public override void OnUpdateElements(PartialPool partialPool)
		{
		}

		internal void Deserialize(int id, int faceID, Color32 color32)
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

		public EdFaceColor Get(int id)
		{
			return default(EdFaceColor);
		}

		public override void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset)
		{
		}

		private void Add(int id, EdElemHeader header, EdFaceColor faceColor, EdElemOffset elemOffset)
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

		public void SetColor(int id, Color32 color32)
		{
		}

		public Color32 GetColor(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color32);
		}
	}
}
