using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public struct DataStructurePathData
	{
		[SerializeField]
		public string[] pathNames;

		public void Deserialize(ref PathData source)
		{
		}
	}
}
