using System;

namespace IK
{
	[Flags]
	public enum TargetIK
	{
		None = 0,
		LeftHand = 1,
		RightHand = 2,
		LeftWrist = 4,
		LeftFoot = 8,
		RightFoot = 0x10,
		Neck = 0x20,
		SpineAdaptation = 0x40,
		Armed = 0x80,
		LeftElbow = 0x100,
		RightWrist = 0x200,
		DroppedItemOverridePosition = 0x400,
		HeadAdaptation = 0x800,
		WeaponMagazine = 0x1000
	}
}
