using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Arrest;
using Game.Battle.Ui.Surrender;
using Models.Models.BattleCharacter;

namespace Game.Battle.Surrender.Updaters
{
	public class SurrenderAnimationUpdater : IUpdater
	{
		private readonly SurrenderHighlightAnimationView _surrenderHighlightAnimationView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly PlayerSurrenderArrestViewDescription _surrenderViewDescription;

		public SurrenderAnimationUpdater(SurrenderHighlightAnimationView surrenderHighlightAnimationView, IBattleEntitiesModel battleEntitiesModel, INow now, PlayerSurrenderArrestViewDescription surrenderViewDescription)
		{
		}

		public void Update()
		{
		}

		private bool GetIsDistanceBetweenCharactersCorrect(BattleCharacterModel first, BattleCharacterModel second)
		{
			return false;
		}
	}
}
