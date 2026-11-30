using UnityEngine;

namespace Game.Battle.Cheats.CarSettings
{
	public class CarSettingsCheatView : MonoBehaviour
	{
		public float SuspensionRestLength;

		public float SuspensionUpperLimit;

		public float SuspensionLowerLimit;

		public float SuspensionSpringStiffnessPercent;

		public float SuspensionSpringDamperCompressionPercent;

		public float SuspensionSpringDamperReboundPercent;

		public float WheelRadius;

		public AnimationCurve FWLongFrictionCurve;

		public AnimationCurve FWLatFrictionCurve;

		public float FWFrictionStiffness;

		public float FWBlockFrictionStiffness;

		public AnimationCurve BWLongFrictionCurve;

		public AnimationCurve BWLatFrictionCurve;

		public float BWFrictionStiffness;

		public float BWBlockFrictionStiffness;

		public float FrictionForceApplyOffsetYAlongLinkDirection;

		public AnimationCurve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve;

		public float MaxSteeringAngle;

		public AnimationCurve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve;

		public float SteeringAngleChangeSpeed;

		public CarSettingsCheatTransmissionGear[] ForwardGears;

		public float DriveForceAcceleration;

		public float ReverseDriveForceAcceleration;

		public float BrakeForceAcceleration;

		public long GearShiftDuration;

		public long GearShiftCooldown;

		public float NotFullGroundedAngularDrag;

		public float FullGroundedAngularDragZ;

		public float BurnoutStartMaxLinearVelocity;

		public float BurnoutStartMaxAngularVelocity;

		public float BurnoutMaxLinearVelocity;

		public float BurnoutMaxAngularVelocity;

		public float BurnoutTorqueAcceleration;

		public float BurnoutRotationAxisPairFrictionStiffness;

		public float BurnoutOuterFrictionStiffness;

		public long EngineStartDuration;

		public long EngineStopDuration;

		public float EngineMinNormalizedSpeedForHandling;

		public CarSettingsCheatUpgradesItem[] UpgradesEcu;

		public CarSettingsCheatUpgradesItem[] UpgradesEngineCooling;

		public CarSettingsCheatUpgradesItem[] UpgradesSteeringRack;

		public CarSettingsCheatUpgradesItem[] UpgradesSuspension;

		public CarSettingsCheatUpgradesItem[] UpgradesTurbocharger;

		public bool FillSuspensionWithReferencesData;

		public bool FillSuspensionWithOverrideData;

		public bool SetNewSuspensionSettings;

		public bool FillTireFrictionWithReferencesData;

		public bool FillTireFrictionWithOverrideData;

		public bool SetNewTireFrictionSettings;

		public bool FillSteeringWithReferencesData;

		public bool FillSteeringWithOverrideData;

		public bool SetNewSteeringSettings;

		public bool FillTransmissionWithReferencesData;

		public bool FillTransmissionWithOverrideData;

		public bool SetNewTransmissionSettings;

		public bool FillPhysicsDragWithReferencesData;

		public bool FillPhysicsDragWithOverrideData;

		public bool SetNewPhysicsDragSettings;

		public bool FillBurnoutWithReferencesData;

		public bool FillBurnoutWithOverrideData;

		public bool SetNewBurnoutSettings;

		public bool FillEngineWithReferencesData;

		public bool FillEngineWithOverrideData;

		public bool SetNewEngineSettings;

		public bool FillUpgradesWithReferencesData;

		public bool FillUpgradesWithOverrideData;

		public bool SetNewUpgradesSettings;

		public int SelectedCarIndex;
	}
}
