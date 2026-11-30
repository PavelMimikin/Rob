using System.Collections.Generic;
using Core.Updater;
using Game.Battle.Entities.BuyerEntity;
using Game.Battle.EntityModel.Player;
using Game.Battle.Map;
using Game.Battle.Markers;
using Game.Global.Tutorial;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.Tutorial
{
	public class CityTakeCashTutorialUpdater : IUpdater
	{
		private readonly Vector3 _markerOffset;

		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly LocationScreenViewModel _locationScreenViewModel;

		private readonly List<IMarkerModel> _markers;

		private readonly List<IMapMarkerModel> _mapMarkers;

		private bool _isActive;

		private bool _hasCashItemsCount;

		private int _cashItemsCount;

		private bool _isTakingCashStarted;

		private BuyerCashLootNodeEntityModel _questLootNode;

		public CityTakeCashTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel)
		{
		}

		public void Update()
		{
		}

		private void ResetState()
		{
		}

		private int CountCashItems(PlayerEntityModel player)
		{
			return 0;
		}

		private bool IsTakingCashFromLootNode(PlayerEntityModel player)
		{
			return false;
		}

		private void CreateMarkers(out BuyerCashLootNodeEntityModel buyerCashLootNode)
		{
			buyerCashLootNode = null;
		}

		private void RemoveMarkers()
		{
		}
	}
}
