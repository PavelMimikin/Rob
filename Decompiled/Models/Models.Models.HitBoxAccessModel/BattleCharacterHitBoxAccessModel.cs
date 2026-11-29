using Models.Models.BattleCharacterStateModel;

namespace Models.Models.HitBoxAccessModel;

public class BattleCharacterHitBoxAccessModel : IHitBoxAccessModel
{
	private readonly IBattleCharacterStateModel _battleCharacterStateModel;

	public bool IsHaveAccess => false;

	public BattleCharacterHitBoxAccessModel(IBattleCharacterStateModel battleCharacterStateModel)
	{
	}
}
