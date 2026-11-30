using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct MirrorModifierDataPack : UMXModifierDataPack
	{
		[Key(0)]
		public MirrorAxis mirrorAxis;

		[Key(1)]
		public bool flip;

		[Key(2)]
		public int angle;

		[Key(3)]
		public float distance;

		[Key(4)]
		public bool displayOverlayInSourceMesh;

		[Key(5)]
		public bool mirrorInit;

		[Key(6)]
		public Vector3 mirrorPlaneInitCenter;

		[Key(7)]
		public Vector3[] PlaneRect;

		[IgnoreMember]
		public Type ModifierType
		{
			get
			{
				return null;
			}
		}

		public void Serialize(MirrorModifier modifier)
		{
		}

		public void Deserialize(UMXModifier modifier)
		{
		}
	}
}
