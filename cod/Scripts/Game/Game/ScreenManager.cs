using System;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle;
using Game.Realm;
using Inputs;
using Models.References.Location;
using Network.Config;
using Network.Connections;
using Start;

namespace Game
{
	public class ScreenManager : IUpdater
	{
		private readonly INow _now;

		private readonly GameModel _gameModel;

		private readonly ViewContainer _viewContainer;

		private readonly IRoomConnections _roomConnections;

		private readonly InputActions _inputActions;

		private readonly InputHandlersManager _inputHandlersManager;

		private readonly GameConfig _gameConfig;

		private IUpdater _loadingScreenUpdater;

		private IUpdater _currentUpdater;

		public ScreenManager(INow now, GameModel gameModel, ViewContainer viewContainer, IRoomConnections roomConnections, InputActions inputActions, InputHandlersManager inputHandlersManager, GameConfig gameConfig)
		{
		}

		public void CreateLoadingScreenUpdater()
		{
		}

		public IDisposable CreateMainMenuScreenUpdater()
		{
			return null;
		}

		public IDisposable CreateStartGameUpdater()
		{
			return null;
		}

		public IDisposable CreateBattleUpdater()
		{
			return null;
		}

		private BattleScreenUpdater ConstructBattleUpdater(IRegisterDisposable disposable, LocationDescription location)
		{
			return null;
		}

		private void RegisterBattleModelForTesters(BattleModel battleModel)
		{
		}

		public IDisposable CreateRealmUpdater()
		{
			return null;
		}

		private void RegisterRealmModelForTesters(RealmModel realmModel)
		{
		}

		private IDisposable Register(RegisterDisposable disposable, IUpdater updater)
		{
			return null;
		}

		public void Update()
		{
		}
	}
}
