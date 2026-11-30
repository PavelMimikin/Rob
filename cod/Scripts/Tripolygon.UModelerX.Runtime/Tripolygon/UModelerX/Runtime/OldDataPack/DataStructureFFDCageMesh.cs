using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureFFDCageMesh
	{
		[SerializeField]
		public EdMesh mesh;

		[SerializeField]
		public FFDModifier ffdModifier;
	}
}
