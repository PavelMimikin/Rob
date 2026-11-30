using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVFaceUnwrapCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		private List<int> clearFaceIDs;

		private List<Vector2> unwrappedUVs;

		private List<int> unwrappedNewUVIDs;

		private List<int> unwrappedNewsVertexIDs;

		private List<int> unwrappedLoopIDs;

		private List<int> unwrappedUVIDs;

		private List<int> unwrappedUVsVertexIDs;

		[SerializeField]
		public int UVChannel;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] SelectedFaceIDs { get; set; }

		[field: SerializeField]
		public bool Individual { get; set; }

		[field: SerializeField]
		public bool Cancel { get; set; }

		[field: SerializeField]
		public int[] LoopIDs { get; set; }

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

		private void UVClear()
		{
		}

		private void IndividualUnwrap()
		{
		}

		private int GetNewUVIndex()
		{
			return 0;
		}

		private int GetNewUVID(int uvData)
		{
			return 0;
		}

		private void CollectiveUnwrap()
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

		private UVFaceUnwrapCommand()
		{
		}

		public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inSelectedFaceIDs)
		{
		}

		public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inSelectedFaceIDs, bool inIndividual)
		{
		}

		public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inSelectedFaceIDs, int uvChannel, bool inIndividual)
		{
		}

		public UVFaceUnwrapCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inSelectedFaceIDs, int uvChannel, bool inIndividual, bool unwrapCancel)
		{
		}
	}
}
