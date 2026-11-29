using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.Data.Car;
using Models.Models.CarSpawnUpgradesInfo;
using Models.References.Car;

namespace Models.Messages;

public class CheatSpawnCarMessage : CheatSpawnVehicleMessage
{
	private readonly IPrimitiveData<CarDescription> _description;

	private readonly CarUpgradesSlotsData _upgradesSlots;

	public override string Type => null;

	public CarDescription Description => null;

	public CarUpgradesInfo UpgradesInfo => null;

	public unsafe CheatSpawnCarMessage(CarDescription description, in Vector3 position, in Quaternion orientation, CarUpgradesInfo upgradesInfo)
		: base(in *(Vector3*)null, in *(Quaternion*)null)
	{
	}

	public unsafe CheatSpawnCarMessage()
		: base(in *(Vector3*)null, in *(Quaternion*)null)
	{
	}

	private void AddData()
	{
	}
}
