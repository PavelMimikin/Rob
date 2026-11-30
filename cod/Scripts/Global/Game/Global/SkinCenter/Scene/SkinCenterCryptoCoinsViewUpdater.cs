using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterCryptoCoinsViewUpdater : IUpdater
	{
		private readonly SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> _loadingModel;

		private readonly Transform _container;

		private IDisposableContent<Transform> _disposableContent;

		public SkinCenterCryptoCoinsViewUpdater(SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> loadingModel, Transform container, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
