using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using UnityEngine;

namespace Game.Global.CustomizeScene;

public class CustomizeSceneWeaponViewUpdater : IUpdater
{
	private readonly SkinLoadingModel<(string, int)> _loadingModel;

	private readonly WeaponSkinViewDescriptions _viewDescriptions;

	private readonly Transform _viewContainer;

	private IRegisterDisposable _disposable;

	public CustomizeSceneWeaponViewUpdater(SkinLoadingModel<(string, int)> loadingModel, WeaponSkinViewDescriptions viewDescriptions, Transform viewContainer, IRegisterDisposable registerDisposable)
	{
	}

	public void Update()
	{
	}

	private void Dispose()
	{
	}
}
