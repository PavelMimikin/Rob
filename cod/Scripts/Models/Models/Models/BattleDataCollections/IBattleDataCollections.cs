using Models.Models.DataCollection;

namespace Models.Models.BattleDataCollections
{
	public interface IBattleDataCollections
	{
		IDataCollection Players { get; }

		IDataCollection PlayerCharacters { get; }

		IDataCollection Entities { get; }
	}
}
