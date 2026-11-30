using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;
using Game.Global.Tutorial;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingOutcomeViewUpdater : UpdaterPoolItem, IUpdater
	{
		private MoneyLaunderingOutcomeView _view;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private TutorialModel _tutorialModel;

		public MoneyLaunderingOutcomeViewUpdater Init(MoneyLaunderingOutcomeView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel, TutorialModel tutorialModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
