using System.Numerics;
using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public abstract class CheatSpawnVehicleMessage : Message
{
	private readonly IPrimitiveData<float> _positionX;

	private readonly IPrimitiveData<float> _positionY;

	private readonly IPrimitiveData<float> _positionZ;

	private readonly IPrimitiveData<float> _orientationX;

	private readonly IPrimitiveData<float> _orientationY;

	private readonly IPrimitiveData<float> _orientationZ;

	private readonly IPrimitiveData<float> _orientationW;

	public Vector3 Position => default;

	public Quaternion Orientation => default;

	protected CheatSpawnVehicleMessage(in Vector3 position, in Quaternion orientation)
	{
	}

	protected CheatSpawnVehicleMessage()
	{
	}
}
