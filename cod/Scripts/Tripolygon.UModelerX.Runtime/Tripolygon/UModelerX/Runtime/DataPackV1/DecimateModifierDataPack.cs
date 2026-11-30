using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class DecimateModifierDataPack : UMXModifierDataPack
	{
		[Key(4)]
		public bool PreserveBorderEdges;

		[Key(5)]
		public bool PreserveUVSeamEdges;

		[Key(6)]
		public bool PreserveUVFoldoverEdges;

		[Key(7)]
		public bool EnableSmartLink;

		[Key(8)]
		public int MaxIterationCount;

		[Key(9)]
		public float Agressiveness;

		[Key(10)]
		public float Ratio;

		[Key(11)]
		public bool PreserveSurfaceCurvature;

		[Key(12)]
		public bool PreviewOverlay;

		[Key(13)]
		public bool BuildOnChange;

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
