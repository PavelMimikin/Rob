using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;

namespace Models.Models.Roulette;

public class CharacterRouletteRewardModel
{
	public IPrimitiveModel<int> CharacterRouletteReward { get; }

	public bool HasReward => false;

	public CharacterRouletteRewardModel(IPrimitiveData<int> data)
	{
	}
}
