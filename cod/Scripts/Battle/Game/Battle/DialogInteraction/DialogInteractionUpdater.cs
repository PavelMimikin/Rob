using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.References;

namespace Game.Battle.DialogInteraction
{
	public class DialogInteractionUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public DialogInteractionUpdater(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IReadOnlyDictionary<int, BattleCharacterEntityView> characterEntityViews, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
