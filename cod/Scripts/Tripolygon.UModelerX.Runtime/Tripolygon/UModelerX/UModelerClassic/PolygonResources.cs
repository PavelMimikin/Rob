using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public abstract class PolygonResources
	{
		[SerializeField]
		private List<PolygonAndID> polygonsAndIDs_;

		[SerializeField]
		private ulong instanceID_;

		public virtual void Read(BinaryReader binaryReader)
		{
		}
	}
}
