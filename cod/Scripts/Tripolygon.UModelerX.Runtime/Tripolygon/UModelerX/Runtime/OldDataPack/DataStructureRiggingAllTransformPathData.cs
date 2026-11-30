using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureRiggingAllTransformPathData
	{
		[SerializeField]
		public PathData[] allBonesPoseName;

		[SerializeField]
		public PathData rootBoneName;
	}
}
