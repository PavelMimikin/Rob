using ClientCore.Time;
using Core.Updater;
using Models.HitBox.Data;
using Models.Models.HitBoxes;
using Models.References;

namespace Game.Battle.HitBoxes
{
	public class PlayerHitBoxDebugUpdater : IUpdater
	{
		private readonly HitBoxesModel _playerDebugHitBoxesModel;

		private readonly HitBoxCharactersData _hitBoxCharactersData;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _time;

		private readonly BattleModeDescription _battleMode;

		private readonly int _hitBoxId;

		public PlayerHitBoxDebugUpdater(HitBoxesModel playerDebugHitBoxesModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, BattleModeDescription battleMode)
		{
		}

		public void Update()
		{
		}
	}
}
