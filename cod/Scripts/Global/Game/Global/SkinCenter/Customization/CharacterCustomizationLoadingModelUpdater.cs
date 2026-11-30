using System.Threading.Tasks;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Models.Models.CustomizationModel;
using Models.Models.CustomizationVersionModel;

namespace Game.Global.SkinCenter.Customization
{
	public class CharacterCustomizationLoadingModelUpdater : IUpdater
	{
		private readonly CharacterCustomizationModel _characterCustomizationModel;

		private readonly ICustomizationModel _customizationModel;

		private readonly ICustomizationVersionModel _versionModel;

		private readonly ISkinLoadingModel<ICustomizationSnapshotModel> _loadingModel;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private ILoadedContentScope _loadedScope;

		private ILoadedContentScope _pendingScope;

		private TaskCompletionSource<bool> _pendingCompletion;

		public CharacterCustomizationLoadingModelUpdater(CharacterCustomizationModel characterCustomizationModel, ICustomizationModel customizationModel, ICustomizationVersionModel versionModel, ISkinLoadingModel<ICustomizationSnapshotModel> loadingModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
