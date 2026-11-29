using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References.Roulette;

namespace Models.Data;

public class RouletteData : CompositeData
{
	public LocationRouletteDescription Description { get; }

	public DictionaryData<RouletteBetDescription, RouletteBetData> BetsData { get; }

	public IntData WinningNumber { get; }

	public IPrimitiveData<RoulettePhaseDescription> Phase { get; }

	public IPrimitiveData<long> PhaseEndTs { get; }

	public RouletteData(LocationRouletteDescription description)
	{
	}
}
