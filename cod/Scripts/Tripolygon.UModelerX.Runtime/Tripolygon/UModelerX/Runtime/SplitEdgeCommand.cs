using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SplitEdgeCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		public List<RecreateFaceData> OriginalFaceDatas;

		public Dictionary<EdUVEdgeKey, Vector2> NewUVs;

		[field: SerializeField]
		public int EdgeID { get; set; }

		[field: SerializeField]
		public Vector3 NewPos { get; set; }

		[field: SerializeField]
		public List<int> OriginalFaceIDs { get; set; }

		[field: SerializeField]
		public List<int> OnlyEdgesVertexIDs { get; set; }

		[field: SerializeField]
		public int NewVertexID { get; private set; }

		[field: SerializeField]
		public List<int> NewUVIDs { get; set; }

		[field: SerializeField]
		public List<int> NewFaceIDs { get; set; }

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		private void InitailizeShelf()
		{
		}

		private void KillElement()
		{
		}

		private void CreateElement()
		{
		}

		public int GetNewFaceID(int originalFaceID)
		{
			return 0;
		}

		public SplitEdgeCommand()
		{
		}

		public SplitEdgeCommand(int inEdgeID, Vector3 inNewPos)
		{
		}
	}
}
