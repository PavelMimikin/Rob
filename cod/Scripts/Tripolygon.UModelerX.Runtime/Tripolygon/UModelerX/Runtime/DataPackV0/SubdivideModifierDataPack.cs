using System;
using Tripolygon.UModelerX.Runtime.MessagePack;
using UMX3rdParty.OpenSubdiv;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct SubdivideModifierDataPack : UMXModifierDataPack
	{
		[Key(0)]
		public int Level;

		[Key(1)]
		public OpenSubdiv.VtxBoundaryInterpolation interpolation;

		[Key(2)]
		public OpenSubdiv.FVarLinearInterpolation fVarLinearInterpolation;

		[Key(3)]
		public bool autoSmoothingGroup;

		[IgnoreMember]
		public Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public void Serialize(SubdivideModifier modifier)
		{
		}

		public void Deserialize(UMXModifier modifier)
		{
		}
	}
}
