using ClientCore.Time;
using Core.Updater;
using Models.Models.BattleCharacter;

namespace Game.Battle
{
	public class DebugPlayerBattleCharacterStaminaViewUpdater : IUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly TimeModel _time;

		private int _lastStaminaAmount;

		public DebugPlayerBattleCharacterStaminaViewUpdater(BattleCharacterModel serverModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
