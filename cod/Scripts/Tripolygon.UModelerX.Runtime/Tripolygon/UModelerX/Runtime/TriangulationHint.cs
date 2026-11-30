using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct TriangulationHint
	{
		[SerializeField]
		public int v0ID;

		[SerializeField]
		public int v1ID;
	}
}
