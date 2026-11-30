using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVFitBoundaryCommand : UVPositionCommand
	{
		[field: SerializeField]
		public AABB UVBoundary { get; set; }

		[field: SerializeField]
		public int[] SelectedFaceIDs { get; set; }

		[field: SerializeField]
		public bool UVFitFull { get; set; }

		public static AABB[] CalculateCells(int count, float spacing)
		{
			return null;
		}

		protected static void CalculateOptimalHorizontalCellCount(int total_cell_count, ref int xCount, ref int yCount)
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private UVFitBoundaryCommand()
		{
		}

		public UVFitBoundaryCommand(UModelerXEditableMesh modelerMesh, AABB inUVBoundary, IEnumerable<int> inFaceIDs, int uvChannel, bool uvFitFull = false)
		{
		}
	}
}
