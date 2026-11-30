using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructurePushModifier : DataStructureOperatorModifier
	{
		[SerializeField]
		public float pushSize;

		public override void Deserialize(UMXModifier modifier)
		{
		}
	}
}
