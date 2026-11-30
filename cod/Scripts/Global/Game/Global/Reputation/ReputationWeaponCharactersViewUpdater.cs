using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using UnityEngine;

namespace Game.Global.Reputation
{
	public class ReputationWeaponCharactersViewUpdater : IUpdater
	{
		private readonly SkinLoadingModel<string> _loadingModel;

		private readonly WeaponSkinViewDescriptions _viewDescriptions;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly CharacterTemporaryModel _character;

		private readonly Transform _maleWeaponParent;

		private readonly Transform _femaleWeaponParent;

		private IDisposableContent<WeaponMaterialView> _maleDisposable;

		private IDisposableContent<WeaponMaterialView> _femaleDisposable;

		public ReputationWeaponCharactersViewUpdater(SkinLoadingModel<string> loadingModel, WeaponSkinViewDescriptions viewDescriptions, ReputationSceneModel reputationSceneModel, Transform maleWeaponParent, Transform femaleWeaponParent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void CreateWeapon()
		{
		}

		private void Dispose()
		{
		}
	}
}
