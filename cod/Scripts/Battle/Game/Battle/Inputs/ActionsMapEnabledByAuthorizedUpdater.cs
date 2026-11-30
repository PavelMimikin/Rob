using Core;
using Core.Updater;
using Game.Global.Inputs;
using GameStates;

namespace Game.Battle.Inputs
{
	public class ActionsMapEnabledByAuthorizedUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly RoomConnectionInfo _roomConnectionInfo;

		private readonly InputEnabledModel _actionMap;

		private bool _enabled;

		public ActionsMapEnabledByAuthorizedUpdater(BattleModel battleModel, RoomConnectionInfo roomConnectionInfo, InputEnabledModel actionMap, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
