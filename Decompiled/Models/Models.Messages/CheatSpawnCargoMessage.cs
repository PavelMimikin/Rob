using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Cargo;

namespace Models.Messages;

public class CheatSpawnCargoMessage : Message
{
	private readonly IPrimitiveData<CargoDescription> _cargo;

	private readonly CargoCumulativePointsData _cumulativePoints;

	public CargoDescription Cargo => null;

	public int CumulativePoints => 0;

	public override string Type => null;

	public CheatSpawnCargoMessage(CargoDescription cargo, int cumulativePoints = 0)
	{
	}

	public CheatSpawnCargoMessage()
	{
	}
}
