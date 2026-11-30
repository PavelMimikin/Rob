using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdFaceTriangulationHintPool : EdExtraPool, IExtraPoolType, IExtraPool<EdFaceTriangulationHint>
	{
		[SerializeField]
		private EdFaceTriangulationHint[] faceTriangulationHints;

		public EdFaceTriangulationHint[] FaceTriangulationHints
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

		public void UpdateElement(EdElemHeader header, EdFaceTriangulationHint data)
		{
		}

		public void UpdateElement(List<EdElemHeader> headers, List<EdFaceTriangulationHint> inFaceTriangulationHint)
		{
		}

		public override void OnUpdateElements(PartialPool partialPool)
		{
		}

		internal void Deserialize(int id, EdFaceTriangulationHint faceTriangulationHint)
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

		public EdFaceTriangulationHint Get(int id)
		{
			return default(EdFaceTriangulationHint);
		}

		public void Set(int id, EdFaceTriangulationHint edFaceTriangulationHint)
		{
		}

		public override void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset)
		{
		}

		private void Add(int id, EdElemHeader header, EdFaceTriangulationHint faceTriangulationHint, EdElemOffset elemOffset)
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

		public int GetFaceID(int extraID)
		{
			return 0;
		}

		public void SetFaceTriangulationHints(int id, List<TriangulationHint> faceTriangulationHints)
		{
		}

		public List<TriangulationHint> GeFaceTriangulationHints(int extraID)
		{
			return null;
		}
	}
}
