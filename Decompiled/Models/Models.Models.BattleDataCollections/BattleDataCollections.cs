using Models.Models.DataCollection;

namespace Models.Models.BattleDataCollections;

public class BattleDataCollections : IBattleDataCollections
{
	public IDataCollection Players { get; }

	public IDataCollection PlayerCharacters { get; }

	public IDataCollection Entities { get; }
}
