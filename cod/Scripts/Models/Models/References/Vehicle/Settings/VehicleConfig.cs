using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Vehicle.Settings
{
	[BinarySerializable]
	public class VehicleConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxWheelsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CLeaveDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDelayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionPredictionLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CUnderWaterStateHysteresis_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CUnderWaterLinearDrag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CUnderWaterAngularDrag_003Ek__BackingField;

		public int MaxWheelsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxWheelsCount_003Ek__BackingField;
			}
		}

		public long LeaveDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveDuration_003Ek__BackingField;
			}
		}

		public long DelayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem
		{
			[CompilerGenerated]
			get
			{
				return _003CDelayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem_003Ek__BackingField;
			}
		}

		public float SuspensionPredictionLength
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionPredictionLength_003Ek__BackingField;
			}
		}

		public float UnderWaterStateHysteresis
		{
			[CompilerGenerated]
			get
			{
				return _003CUnderWaterStateHysteresis_003Ek__BackingField;
			}
		}

		public float UnderWaterLinearDrag
		{
			[CompilerGenerated]
			get
			{
				return _003CUnderWaterLinearDrag_003Ek__BackingField;
			}
		}

		public float UnderWaterAngularDrag
		{
			[CompilerGenerated]
			get
			{
				return _003CUnderWaterAngularDrag_003Ek__BackingField;
			}
		}

		public VehicleConfig(int maxWheelsCount, long leaveDuration, long delayToFindOutPlayerIntentionToLeaveVehicleInsteadOfInteractingWithTargetSystem, float suspensionPredictionLength, float underWaterStateHysteresis, float underWaterLinearDrag, float underWaterAngularDrag)
		{
		}
	}
}
