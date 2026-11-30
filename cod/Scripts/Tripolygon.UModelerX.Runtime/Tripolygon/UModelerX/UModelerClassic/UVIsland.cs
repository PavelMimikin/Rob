using System;
using System.IO;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class UVIsland : PolygonResources
	{
		[SerializeField]
		public bool selected;

		public override void Read(BinaryReader binaryReader)
		{
		}
	}
}
