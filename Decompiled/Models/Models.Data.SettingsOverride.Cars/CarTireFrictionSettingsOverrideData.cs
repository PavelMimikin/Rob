using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars;

public class CarTireFrictionSettingsOverrideData : CompositeData
{
	public IPrimitiveData<int> DataVersion { get; }

	public IPrimitiveData<byte[]> FWLongFrictionCurve { get; }

	public IPrimitiveData<byte[]> FWLatFrictionCurve { get; }

	public IPrimitiveData<float> FWFrictionStiffness { get; }

	public IPrimitiveData<float> FWBlockFrictionStiffness { get; }

	public IPrimitiveData<byte[]> BWLongFrictionCurve { get; }

	public IPrimitiveData<byte[]> BWLatFrictionCurve { get; }

	public IPrimitiveData<float> BWFrictionStiffness { get; }

	public IPrimitiveData<float> BWBlockFrictionStiffness { get; }

	public IPrimitiveData<float> FrictionForceApplyOffsetYAlongLinkDirection { get; }
}
