using UnityEngine;

namespace Game.Battle.Cheats.HelicopterSettings
{
	public class HelicopterSettingsCheatView : MonoBehaviour
	{
		public long EngineStartDuration;

		public long EngineStopDuration;

		public float EngineMinNormalizedSpeedForHandling;

		public float MainRotorCruiseAcceleration;

		public float MainRotorThrustMaxAcceleration;

		public float MainRotorThrustMaxDeceleration;

		public float MaxPositiveVerticalVelocity;

		public float MaxNegativeVerticalVelocity;

		public float MaxHeightSoft;

		public float MaxHeightHard;

		public float LinearVelocityDamping;

		public float RotationResistanceAroundX;

		public float RotationResistanceAroundY;

		public float RotationResistanceAroundZ;

		public float TiltAccelerationAroundX;

		public float TiltAccelerationAroundZ;

		public float RotationAccelerationAroundY;

		public float MaxTiltAngleDegree;

		public float TiltAdditionalForceModifier;

		public float SideSlipForceModifier;

		public float SideSlipTorqueModifier;

		public float SuspensionRestLength;

		public float SuspensionUpperLimit;

		public float SuspensionLowerLimit;

		public float SuspensionSpringStiffnessPercent;

		public float SuspensionSpringDamperCompressionPercent;

		public float SuspensionSpringDamperReboundPercent;

		public float WheelRadius;

		public float FrictionAcceleration;

		public bool FillHandlingWithReferencesData;

		public bool FillHandlingWithOverrideData;

		public bool SetNewHandlingSettings;

		public bool FillSuspensionWithReferencesData;

		public bool FillSuspensionWithOverrideData;

		public bool SetNewSuspensionSettings;

		public bool FillChassisWithReferencesData;

		public bool FillChassisWithOverrideData;

		public bool SetNewChassisSettings;

		public bool FillEngineWithReferencesData;

		public bool FillEngineWithOverrideData;

		public bool SetNewEngineSettings;

		public int SelectedHelicopterIndex;
	}
}
