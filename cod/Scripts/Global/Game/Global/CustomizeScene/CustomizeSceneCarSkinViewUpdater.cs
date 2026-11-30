using System;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Entities.Car;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCarSkinViewUpdater : IUpdater
	{
		private readonly SkinLoadingModel<string> _carLoadingModel;

		private readonly CarSkinViewDescriptions _viewDescriptions;

		private readonly Transform _vehicleContainer;

		private readonly Func<bool> _isVisibleFunc;

		private IDisposableContent<SkinCenterDecorativeCarView> _vehicleDisposableContent;

		public CustomizeSceneCarSkinViewUpdater(SkinLoadingModel<string> carLoadingModel, CarSkinViewDescriptions viewDescriptions, Transform vehicleContainer, Func<bool> isVisibleFunc, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}

		private void Init()
		{
		}
	}
}
