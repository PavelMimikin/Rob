using System;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.Scene;
using Game.Global.SkinCenter.ViewDescriptions;
using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneHelicopterSkinViewUpdater : IUpdater
	{
		private readonly SkinLoadingModel<string> _helicopterLoadingModel;

		private readonly HelicopterSkinViewDescriptions _viewDescriptions;

		private readonly Transform _vehicleContainer;

		private readonly Func<bool> _isVisibleFunc;

		private IDisposableContent<SkinCenterDecorativeHelicopterView> _vehicleDisposableContent;

		public CustomizeSceneHelicopterSkinViewUpdater(SkinLoadingModel<string> helicopterLoadingModel, HelicopterSkinViewDescriptions viewDescriptions, Transform vehicleContainer, Func<bool> isVisibleFunc, IRegisterDisposable registerDisposable)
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
