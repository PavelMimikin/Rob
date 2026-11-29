using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages;

public class CheatSpawnHelicopterMessage : CheatSpawnVehicleMessage
{
	private readonly IPrimitiveData<HelicopterDescription> _description;

	public override string Type => null;

	public HelicopterDescription Description => null;

	public unsafe CheatSpawnHelicopterMessage(HelicopterDescription description, in Vector3 position, in Quaternion orientation)
		: base(in *(Vector3*)null, in *(Quaternion*)null)
	{
	}

	public unsafe CheatSpawnHelicopterMessage()
		: base(in *(Vector3*)null, in *(Quaternion*)null)
	{
	}

	private void AddData()
	{
	}
}
