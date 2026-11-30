using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.Customization.Views;
using Game.Shared;
using Models.Models.RegionConnection;

namespace Game.MainMenu
{
	public class MainMenuCustomizationUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly MainMenuGlobalModel _mainMenuGlobalModel;

		private readonly MainMenuModel _mainMenuModel;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly MainMenuSceneView _sceneView;

		private readonly RegionConnectionModel _userRegionModel;

		private readonly CharacterCustomizationModel _customizationModel;

		private readonly CharacterCustomizationViewModel _maleCustomizationViewModel;

		private readonly CharacterCustomizationViewModel _femaleCustomizationViewModel;

		private readonly IUpdater _updater;

		private readonly List<IUpdater> _updaters;

		private bool? _isInRegion;

		private IRegisterDisposable _disposable;

		public MainMenuCustomizationUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, MainMenuGlobalModel mainMenuGlobalModel, MainMenuModel mainMenuModel, NetworkStatusModel networkStatusModel, MainMenuSceneView sceneView, IRegisterDisposable disposable)
		{
		}

		private void RefillList()
		{
		}

		public void Update()
		{
		}
	}
}
