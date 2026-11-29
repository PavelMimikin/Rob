using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Helicopters;

public class HelicopterHandlingSettingsOverrideData : CompositeData
{
	public IPrimitiveData<bool> OverrideEnabled { get; }

	public IPrimitiveData<float> MainRotorCruiseAcceleration { get; }

	public IPrimitiveData<float> MainRotorThrustMaxAcceleration { get; }

	public IPrimitiveData<float> MainRotorThrustMaxDeceleration { get; }

	public IPrimitiveData<float> MaxPositiveVerticalVelocity { get; }

	public IPrimitiveData<float> MaxNegativeVerticalVelocity { get; }

	public IPrimitiveData<float> MaxHeightSoft { get; }

	public IPrimitiveData<float> MaxHeightHard { get; }

	public IPrimitiveData<float> LinearVelocityDamping { get; }

	public IPrimitiveData<float> RotationResistanceAroundX { get; }

	public IPrimitiveData<float> RotationResistanceAroundY { get; }

	public IPrimitiveData<float> RotationResistanceAroundZ { get; }

	public IPrimitiveData<float> TiltAccelerationAroundX { get; }

	public IPrimitiveData<float> TiltAccelerationAroundZ { get; }

	public IPrimitiveData<float> RotationAccelerationAroundY { get; }

	public IPrimitiveData<float> MaxTiltAngleCos { get; }

	public IPrimitiveData<float> TiltAdditionalForceModifier { get; }

	public IPrimitiveData<float> SideSlipForceModifier { get; }

	public IPrimitiveData<float> SideSlipTorqueModifier { get; }
}
