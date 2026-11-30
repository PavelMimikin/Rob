using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	public class DataStructureFFDModifier : DataStructureOperatorModifier
	{
		[Serializable]
		public struct Properties
		{
			public Vector3[] Points;

			public Vector3 BoundMin;

			public Vector3 BoundMax;
		}

		[Serializable]
		public struct DataStructureFFDCageMesh
		{
			public struct InstanceIDCage
			{
				public int instanceID;
			}

			public InstanceIDCage ffdModifier;

			public InstanceIDCage mesh;
		}

		[SerializeField]
		public Properties properties;

		[SerializeField]
		public DataStructureFFDCageMesh cageMesh;

		public override void Deserialize(UMXModifier modifier)
		{
		}
	}
}
