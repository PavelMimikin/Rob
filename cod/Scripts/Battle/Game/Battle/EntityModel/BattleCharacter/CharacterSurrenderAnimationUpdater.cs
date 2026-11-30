using Core.Updater;
using Models.Models.Knockdown;
using Models.Models.Surrender;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterSurrenderAnimationUpdater : IUpdater
	{
		private readonly SurrenderStateModel _surrenderStateModel;

		private readonly CharacterAnimationView _animationView;

		private readonly KnockdownModel _knockdownModel;

		private bool _isSurrender;

		public CharacterSurrenderAnimationUpdater(SurrenderStateModel surrenderStateModel, CharacterAnimationView animationView, KnockdownModel knockdownModel)
		{
		}

		public void Update()
		{
		}
	}
}
