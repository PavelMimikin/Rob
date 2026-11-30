using ClientCore.Time;
using Core.Updater;
using Models.Models.BattleCharacter;

namespace Game.Battle
{
	public class DebugPlayerEquipDelayUpdater : IUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly TimeModel _time;

		public DebugPlayerEquipDelayUpdater(BattleCharacterModel serverModel, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
