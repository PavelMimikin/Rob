using Framework.Replication.Data.Primitive;
using Models.Data.Car;

namespace Models.Models.CarSteering;

public class CarSteeringModel
{
	private readonly IPrimitiveData<float> _angle;

	private readonly IPrimitiveData<bool> _forceSteeringToLeft;

	private readonly IPrimitiveData<long> _forceSteeringEndTs;

	public float Angle
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool IsForceSteering => false;

	public bool IsForceSteeringToLeft => false;

	public bool IsForceSteeringToRight => false;

	public long ForceSteeringEndTs => 0L;

	public CarSteeringModel(CarSteeringData data)
	{
	}

	public void SetForceSteering(long endTs, bool isLeft)
	{
	}

	public void ClearForceSteering()
	{
	}

	private void SetForceSteeringToLeft(bool value)
	{
	}

	private void SetForceSteeringEndTs(long value)
	{
	}
}
