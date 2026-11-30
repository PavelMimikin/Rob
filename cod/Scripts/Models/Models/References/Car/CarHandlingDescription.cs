using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarHandlingDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CDriveAxleBias_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBrakeAxleBias_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHandBreakAcceleration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CForwardMaxVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBackwardMaxVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAccelerationWindowMaxVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CParkingVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CParkingStopVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CParkingMaxDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFlipMaxLinearVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFlipMaxAngularVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDriftingLateralLinearVelocityRatioOnBackAxis_003Ek__BackingField;

		public float DriveAxleBias
		{
			[CompilerGenerated]
			get
			{
				return _003CDriveAxleBias_003Ek__BackingField;
			}
		}

		public float BrakeAxleBias
		{
			[CompilerGenerated]
			get
			{
				return _003CBrakeAxleBias_003Ek__BackingField;
			}
		}

		public float HandBreakAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CHandBreakAcceleration_003Ek__BackingField;
			}
		}

		public float ForwardMaxVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CForwardMaxVelocity_003Ek__BackingField;
			}
		}

		public float BackwardMaxVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CBackwardMaxVelocity_003Ek__BackingField;
			}
		}

		public float AccelerationWindowMaxVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CAccelerationWindowMaxVelocity_003Ek__BackingField;
			}
		}

		public float ParkingVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CParkingVelocity_003Ek__BackingField;
			}
		}

		public float ParkingStopVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CParkingStopVelocity_003Ek__BackingField;
			}
		}

		public int ParkingMaxDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CParkingMaxDuration_003Ek__BackingField;
			}
		}

		public float FlipMaxLinearVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CFlipMaxLinearVelocity_003Ek__BackingField;
			}
		}

		public float FlipMaxAngularVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CFlipMaxAngularVelocity_003Ek__BackingField;
			}
		}

		public float DriftingLateralLinearVelocityRatioOnBackAxis
		{
			[CompilerGenerated]
			get
			{
				return _003CDriftingLateralLinearVelocityRatioOnBackAxis_003Ek__BackingField;
			}
		}

		public CarHandlingDescription(string id, int index, float driveAxleBias, float brakeAxleBias, float handBreakAcceleration, float forwardMaxVelocity, float backwardMaxVelocity, float accelerationWindowMaxVelocity, float parkingVelocity, float parkingStopVelocity, int parkingMaxDuration, float flipMaxLinearVelocity, float flipMaxAngularVelocity, float driftingLateralLinearVelocityRatioOnBackAxis)
			: base(null, 0)
		{
		}
	}
}
