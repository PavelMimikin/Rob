using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class SmoothingGroupManager
	{
		[SerializeField]
		private List<SmoothingGroup> smoothing_groups_;

		[SerializeField]
		private byte[] smoothingGroupStream_;

		public void AfterDeserialize(int editMeshVersion)
		{
		}
	}
}
