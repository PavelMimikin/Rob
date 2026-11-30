using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVPackCommand : UVPositionCommand
	{
		[SerializeField]
		public int[][] IslandFaceIDs;

		public Vector2[] PackedUVs;

		public float Padding;

		public bool UseHoles;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		private List<Vector2[]> GetIslandBoundaries(int[] faceIDs, int uvChannel)
		{
			return null;
		}

		private void Initialize(int[][] islandFaceIDs, PolygonUVIsland[] uvGroups, float[] islandAreas)
		{
		}

		private bool PlaceAllIslandsInUnitSquare(IEnumerable<PolygonUVIsland> islands, float[] meshAreas, float step = 0.02f, bool useHoles = true)
		{
			return false;
		}

		private void ApplyFinalFillingScale(PolygonUVIsland[] islands)
		{
		}

		public UVPackCommand(int[][] islandFaceIDs, int uvChannel)
		{
		}
	}
}
