using System;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class EdExtraPool : EdElemPool
	{
		protected Dictionary<int, int> indexCache;

		public Dictionary<int, int> IndexCache
		{
			get
			{
				return null;
			}
		}

		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		~EdExtraPool()
		{
		}

		public override void OnAfterDeserialize()
		{
		}

		public abstract void RemapIDs(EdElemPoolIDMapper idMapper);

		public void UpdateIndexCache()
		{
		}

		protected abstract int GetKeyID(int extraID);

		protected void SetKeyID(int extraID, int keyID)
		{
		}

		protected abstract void OnSetKeyID(int extraID, int keyID);

		public void Clear()
		{
		}

		public int GetExtraID(int keyID)
		{
			return 0;
		}

		public bool TryExtraID(int keyID, out int extraID)
		{
			extraID = default(int);
			return false;
		}

		public void KillExtraID(int extraID)
		{
		}

		public void KillByKeyID(int keyID)
		{
		}

		public virtual void CloneExtraPool(EdExtraPool expandablePool)
		{
		}

		public virtual void CopyExtraPool(EdExtraPool expandablePool)
		{
		}

		public void UpdateElementsPartialPool(PartialPool partialPool)
		{
		}

		public virtual void OnUpdateElements(PartialPool partialPool)
		{
		}

		public override void Empty()
		{
		}

		public virtual void AddVertex(int vertexID, EdMesh edMesh)
		{
		}

		public virtual void AddEdge(int edgeID, EdMesh edMesh)
		{
		}

		public virtual void AddLoop(int loopID, EdMesh edMesh)
		{
		}

		public virtual void AddFace(int faceID, EdMesh edMesh)
		{
		}

		public virtual void AddFaceHole(int faceHoleID, EdMesh edMesh)
		{
		}

		public virtual void AddUV(int uvID, EdMesh edMesh)
		{
		}

		public virtual void ClearDead(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}

		public abstract void Join(EdExtraPool joinExtraPool, EdElemOffset elemOffset);
	}
}
