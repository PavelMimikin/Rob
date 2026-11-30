using System;
using System.IO;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class SmoothingGroup : PolygonResources
	{
		[SerializeField]
		public string name;

		public override void Read(BinaryReader binaryReader)
		{
		}
	}
}
