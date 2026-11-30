using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterCrateViewUpdater : IUpdater
	{
		private readonly SkinLoadingModel<bool> _loadingModel;

		private readonly LoadedComponentContent<Transform> _model;

		private readonly Transform _container;

		private IDisposableContent<Transform> _disposableContent;

		public SkinCenterCrateViewUpdater(SkinLoadingModel<bool> loadingModel, LoadedComponentContent<Transform> model, Transform container, IRegisterDisposable registerDisposable)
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
