using Content.ContentWrappers;
using Core;
using Core.Updater;
using Framework.Core.Now;

namespace Game.Global.BattlePass
{
	public class BattlePassContentLoadingUpdater : IUpdater
	{
		private readonly BattlePassContentLoadingModel _model;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly INow _now;

		private readonly BattlePassViewDescriptions _viewDescriptions;

		private bool _wasSet;

		private BattlePassViewDescription _target;

		private LoadedContentScope _pendingScope;

		private LoadedContentScope _loadedScope;

		public BattlePassContentLoadingUpdater(BattlePassContentLoadingModel model, ScopesLoadingModel scopesLoadingModel, INow now, BattlePassViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void StartLoading()
		{
		}

		private void FinishLoading()
		{
		}

		private void UnloadPending()
		{
		}

		private void UnloadLoaded()
		{
		}

		private void Dispose()
		{
		}
	}
}
