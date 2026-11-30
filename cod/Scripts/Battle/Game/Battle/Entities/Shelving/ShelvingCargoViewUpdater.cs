using Core;
using Core.Updater;
using Game.Global;
using Models.Models.Shelving;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingCargoViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public ShelvingCargoViewUpdater(ScopesLoadingModel scopesLoadingModel, ShelvingModel shelving, ShelvingEntityView view, BattleScreenContent content, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
