using System.Collections.Generic;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterEmotionLoadingModelUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly EmotionViewDescriptions _emotionViewDescriptions;

		private readonly ScopesLoadingModel _scopesLoadingModel;

		private readonly SkinLoadingModel<string> _loadingModel;

		private readonly HashSet<ILoadedContentScope> _loadedScopes;

		private ILoadedContentScope _lastScope;

		private int _lastVersion;

		private CharacterSexDescription _lastPreviewSex;

		public SkinCenterEmotionLoadingModelUpdater(SkinCenterDialogModel dialogModel, EmotionViewDescriptions emotionViewDescriptions, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateByPackPreview()
		{
		}

		private void LoadContent()
		{
		}
	}
}
