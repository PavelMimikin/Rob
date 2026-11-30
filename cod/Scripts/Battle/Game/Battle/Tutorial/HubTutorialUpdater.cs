using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles.Views;
using Game.Global.Party;
using Game.Global.Tutorial;
using Game.Locations;
using Models.References;

namespace Game.Battle.Tutorial
{
	public class HubTutorialUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public HubTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, PartyModel partyModel, Dictionary<int, VehicleEntityView> vehicleEntityViews, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
