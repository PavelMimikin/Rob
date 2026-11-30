using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class UVIslandManager
	{
		[SerializeField]
		private List<UVIsland> uvislands_;

		[SerializeField]
		private byte[] uvislandsStream_;

		public void AfterDeserialize(int editMeshVersion)
		{
		}
	}
}
