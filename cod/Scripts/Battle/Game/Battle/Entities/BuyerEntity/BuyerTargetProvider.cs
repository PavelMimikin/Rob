using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Global.Tutorial;
using Game.Targets;
using Models.References.Realm;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerTargetProvider : TargetProvider
	{
		private readonly BuyerTargetActions _buyerTargetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly TutorialModel _tutorialModel;

		private readonly SectorDescription _locationSector;

		public BuyerTargetProvider(BuyerTargetActions buyerTargetActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, TutorialModel tutorialModel, SectorDescription locationSector)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
