using ClientCore.Time;
using Core.Updater;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugAimStateUpdater : IUpdater
	{
		private readonly BattleCharacterModel _model;

		private readonly TimeModel _time;

		private float _previousProgress;

		public DebugAimStateUpdater(BattleCharacterModel model, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
