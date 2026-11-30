using Core.Updater;
using Game.Global.Reputation;
using Game.Global.Tutorial;
using Models.References.GlobalProgression;
using Models.References.Tattoo;

namespace Game.Battle.Tutorial
{
	public class PrisonTattooClaimTutorialUpdater : IUpdater
	{
		private readonly TutorialModel _tutorialModel;

		private readonly BattleModel _battleModel;

		private readonly ImprisonmentAwardClaimStateModel _claimStateModel;

		private ImprisonmentAwardItemDescription _resolvedAwardItemDescription;

		private TattooDescription _resolvedTattooDescription;

		public PrisonTattooClaimTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, ImprisonmentAwardClaimStateModel claimStateModel)
		{
		}

		public void Update()
		{
		}

		private bool IsAwardGranted(ImprisonmentAwardItemDescription awardItemDescription)
		{
			return false;
		}
	}
}
