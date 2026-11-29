using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Vehicles;

public class VehicleSuspensionSettingsOverrideData : CompositeData
{
	public IPrimitiveData<bool> OverrideEnabled { get; }

	public IPrimitiveData<float> SuspensionRestLength { get; }

	public IPrimitiveData<float> SuspensionUpperLimit { get; }

	public IPrimitiveData<float> SuspensionLowerLimit { get; }

	public IPrimitiveData<float> SuspensionSpringStiffnessPercent { get; }

	public IPrimitiveData<float> SuspensionSpringDamperCompressionPercent { get; }

	public IPrimitiveData<float> SuspensionSpringDamperReboundPercent { get; }

	public IPrimitiveData<float> WheelRadius { get; }
}
