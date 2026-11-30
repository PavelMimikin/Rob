using System;

namespace Models.Messages
{
	[Flags]
	public enum BotFlags : ulong
	{
		IsMoving = 1uL,
		IsSprinting = 2uL,
		RotateX = 4uL,
		RotateY = 8uL,
		IsFiring = 0x10uL,
		IsCrouching = 0x20uL,
		IsSwappingWeapons = 0x40uL,
		IsJumping = 0x80uL,
		IsHealing = 0x100uL,
		IsInsideCar = 0x200uL,
		IsCircleDrivePattern = 0x400uL,
		IsEightDrivePattern = 0x800uL,
		IsStraightDrivePattern = 0x1000uL,
		IsArmored = 0x2000uL,
		IsAiming = 0x4000uL,
		IsMeleeAttack = 0x10000uL,
		IsUseHideObjects = 0x20000uL,
		IsHoldCargo = 0x40000uL,
		IsInsideHelicopter = 0x80000uL,
		IsSurrender = 0x100000uL,
		IsKnockedDown = 0x200000uL,
		IsKnockedOut = 0x400000uL,
		UseLocationPointsForVehicle = 0x800000uL,
		IsThrowing = 0x1000000uL,
		IsEmotional = 0x2000000uL,
		IsDrivePatternInput1Backward = 0x4000000uL,
		IsDrivePatternInput2Backward = 0x8000000uL,
		IsSurrenderCommand = 0x10000000uL,
		IsReviveCharacterCommand = 0x20000000uL,
		IsHandcuffingCommand = 0x40000000uL,
		IsRemovingHandcuffsCommand = 0x80000000uL,
		IsSirenSwitching = 0x100000000uL,
		IsEnterLeaveUnownedVehicle = 0x200000000uL,
		IsRaider = 0x400000000uL,
		IsImmuneStateActive = 0x800000000uL,
		IsUnlock = 0x1000000000uL,
		IsLooting = 0x2000000000uL,
		IsAccessCommand = 0x4000000000uL,
		IsOfferingBribe = 0x8000000000uL,
		IsAcceptingBribe = 0x10000000000uL,
		IsForceArresting = 0x20000000000uL,
		UseVoiceChat = 0x40000000000uL
	}
}
