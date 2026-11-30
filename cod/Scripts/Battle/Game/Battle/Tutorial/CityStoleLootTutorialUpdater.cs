using Core.Updater;
using Game.Global.Tutorial;
using Models.Models.BattleCharacterPrivate;
using Models.Models.InventoryItemModel;

namespace Game.Battle.Tutorial
{
	public class CityStoleLootTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		public CityStoleLootTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel)
		{
		}

		public void Update()
		{
		}

		private bool HasSomethingValuableForTutorial(BattleCharacterPrivateModel battleCharacterPrivateModel)
		{
			return false;
		}

		private bool IsValuableForTutorial(IInventoryItemModel itemModel)
		{
			return false;
		}
	}
}
