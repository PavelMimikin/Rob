using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureMirrorModifier : DataStructureOperatorModifier
	{
		[Serializable]
		public struct Properties
		{
			public MirrorAxis mirrorAxis;

			public bool flip;

			public int angle;

			public float distance;

			public bool displayOverlayInSourceMesh;
		}

		[SerializeField]
		public bool mirrorInit;

		[SerializeField]
		public Vector3 mirrorPlaneInitCenter;

		[SerializeField]
		public Vector3[] PlaneRect;

		public Properties properties;

		public override void Deserialize(UMXModifier modifier)
		{
		}
	}
}
