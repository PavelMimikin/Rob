using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVAutoLayoutUnwrapCommandNew : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		private List<Vector2> unwrappedUVs;

		private List<int> unwrappedNewUVIDs;

		private List<int> unwrappedNewsVertexIDs;

		private List<int> unwrappedLoopIDs;

		private List<int> unwrappedUVIDs;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] LoopIDs { get; set; }

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public int[] HistoryFaceIDs { get; set; }

		[field: SerializeField]
		public int MaterialIndex { get; set; }

		[field: SerializeField]
		public int UVChannel { get; set; }

		[field: SerializeField]
		public int[] PlacedFaceIDs { get; set; }

		[field: SerializeField]
		public int[] UnwrappedUVIDs { get; private set; }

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

		private int NewUVID(int vertexID, Vector2 coords)
		{
			return 0;
		}

		private Vector2 GetUVCoord(int uvData)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private int GetNewUVID(int uvData)
		{
			return 0;
		}

		private void GetPlaneUVsCoord(int faceID, ref List<Vector2> uvCoords)
		{
		}

		protected void CollectiveUnwrap()
		{
		}

		private void CreateUnwrapUVs()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected void UpdateUnwraps()
		{
		}

		private UVAutoLayoutUnwrapCommandNew()
		{
		}

		public UVAutoLayoutUnwrapCommandNew(UModelerXEditableMesh inModelerMesh, List<int> inFaceIDs, List<int> inHistoryFaceIDs, int inMaterialIndex)
		{
		}
	}
}
