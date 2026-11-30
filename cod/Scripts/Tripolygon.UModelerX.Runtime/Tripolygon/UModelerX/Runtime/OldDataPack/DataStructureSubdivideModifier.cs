using System;
using UMX3rdParty.OpenSubdiv;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureSubdivideModifier : DataStructureOperatorModifier
	{
		[SerializeField]
		public int Level;

		[SerializeField]
		public OpenSubdiv.VtxBoundaryInterpolation interpolation;

		[SerializeField]
		public OpenSubdiv.FVarLinearInterpolation fVarLinearInterpolation;

		[SerializeField]
		public bool autoSmoothingGroup;

		public override void Deserialize(UMXModifier modifier)
		{
		}
	}
}
