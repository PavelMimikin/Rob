using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureShellModifier : DataStructureOperatorModifier
	{
		[SerializeField]
		public float innerAmount;

		[SerializeField]
		public float outerAmount;

		[SerializeField]
		public int segments;

		[SerializeField]
		public bool previewOverlay;

		public override void Deserialize(UMXModifier modifier)
		{
		}
	}
}
