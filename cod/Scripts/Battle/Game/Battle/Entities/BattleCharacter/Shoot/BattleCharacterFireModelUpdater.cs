using ClientCore.Time;
using Core.Updater;
using Models.Models.Fire;
using Models.Models.ShotResultModel;

namespace Game.Battle.Entities.BattleCharacter.Shoot
{
	public class BattleCharacterFireModelUpdater : IUpdater
	{
		private readonly CharacterFireModel _characterFireModel;

		private readonly TimeModel _timeModel;

		private readonly FireModel _fireModel;

		private readonly ShotResultModel _shotResultModel;

		private long _tickIndex;

		public BattleCharacterFireModelUpdater(CharacterFireModel characterFireModel, TimeModel timeModel, FireModel fireModel, ShotResultModel shotResultModel)
		{
		}

		public void Update()
		{
		}
	}
}
