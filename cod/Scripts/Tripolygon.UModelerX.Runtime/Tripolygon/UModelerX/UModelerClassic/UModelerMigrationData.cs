using System;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class UModelerMigrationData
	{
		public Vector3[] VertexPositions;

		public Color[] VertexColors;

		public Vector2[] UVcoords;

		public int[] UVVertexIDs;

		public UModelerFaceMigrationData[] faceDatas;

		public Material[] materials;

		public MirrorMigrationData mirrorData;

		public string assetPath;
	}
}
