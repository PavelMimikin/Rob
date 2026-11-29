using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Car;

public class CarWheelData : CompositeData
{
	public IPrimitiveData<int> SpringLength { get; }

	public IPrimitiveData<bool> IsTouchGround { get; }

	public IPrimitiveData<byte> GroundSurfaceType { get; }

	public IPrimitiveData<int> SlipRatio { get; }

	public IPrimitiveData<bool> IsSlipRatioSignPositive { get; }

	public IPrimitiveData<int> SlipAngle { get; }

	public IPrimitiveData<bool> IsSlipAngleSignPositive { get; }
}
