using System.Collections.Generic;
using System.Threading.Tasks;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Models.Models.CustomizationModel;
using Models.Models.CustomizationVersionModel;

namespace Game.Global.SkinCenter.Customization
{
	public class CachedCharacterCustomizationLoadingModelUpdater : IUpdater
	{
		private readonly CharacterCustomizationModel _characterCustomizationModel;

		private readonly ICustomizationModel _customizationModel;

		private readonly ICustomizationVersionModel _versionModel;

		private readonly ISkinLoadingModel<ICustomizationSnapshotModel> _loadingModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly HashSet<ILoadedContent> _loadedContents;

		private readonly List<LoadedContentScope> _finishedScopes;

		private LoadedContentScope _loadingScope;

		private TaskCompletionSource<bool> _loadingCompletionSource;

		public CachedCharacterCustomizationLoadingModelUpdater(CharacterCustomizationModel characterCustomizationModel, ICustomizationModel customizationModel, ICustomizationVersionModel versionModel, ISkinLoadingModel<ICustomizationSnapshotModel> loadingModel, ScopesLoadingModel scopesLoadingModel, HashSet<ILoadedContent> loadedContents, IRegisterDisposable disposable)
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

		private void CancelLoading()
		{
		}
	}
}
