using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public class MirrorModifierDataPack : UMXModifierDataPack
	{
		[Key(4)]
		public MirrorAxis mirrorAxis;

		[Key(5)]
		public bool flip;

		[Key(6)]
		public int angle;

		[Key(7)]
		public float distance;

		[Key(8)]
		public bool displayOverlayInSourceMesh;

		[Key(9)]
		public bool mirrorInit;

		[Key(10)]
		public Vector3 mirrorPlaneInitCenter;

		[Key(11)]
		public Vector3[] PlaneRect;

		[Key(12)]
		public bool LockWorldOrigin;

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
