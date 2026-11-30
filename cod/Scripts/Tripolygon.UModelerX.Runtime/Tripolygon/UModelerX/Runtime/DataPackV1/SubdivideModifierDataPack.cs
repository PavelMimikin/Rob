using System;
using Tripolygon.UModelerX.Runtime.MessagePack;
using UMX3rdParty.OpenSubdiv;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class SubdivideModifierDataPack : UMXModifierDataPack
	{
		[Key(4)]
		public int Level;

		[Key(5)]
		public OpenSubdiv.VtxBoundaryInterpolation interpolation;

		[Key(6)]
		public OpenSubdiv.FVarLinearInterpolation fVarLinearInterpolation;

		[Key(7)]
		public bool autoSmoothingGroup;

		[IgnoreMember]
		public override Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public override void Serialize(OperatorModifier operatorModifier)
		{
		}

		public override void Deserialize(OperatorModifier modifier)
		{
		}
	}
}
