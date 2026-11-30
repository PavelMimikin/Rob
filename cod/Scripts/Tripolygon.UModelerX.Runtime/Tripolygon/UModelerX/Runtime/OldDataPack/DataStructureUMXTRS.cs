using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public struct DataStructureUMXTRS
	{
		[SerializeField]
		public Vector3 position;

		[SerializeField]
		public Quaternion rotation;

		[SerializeField]
		public Vector3 scale;

		internal void Deserialize(ref UMXTRS uMXTRS)
		{
		}
	}
}
