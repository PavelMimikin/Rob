using Core.Updater;
using Game.Common;
using Models.References.Car;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.ShopPack;
using Models.References.Weapon;
using UnityEngine.Localization;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterBreadcrumbModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private SkinCenterTab _lastTab;

		public SkinCenterBreadcrumbModelUpdater(SkinCenterDialogModel dialogModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void OnNavigationTab()
		{
		}

		private void OnCharacterTab(CharacterTabDescription character)
		{
		}

		private void OnCharacterColorTab(CharacterTabDescription characterTab, CharacterColorTabDescription colorTab)
		{
		}

		private void OnEmotionTab(EmotionSlotDescription emotionSlotDescription)
		{
		}

		private void OnCarTab(CarSlotDescription carSlotDescription)
		{
		}

		private void OnHelicopterTab(HelicopterSlotDescription helicopterSlotDescription)
		{
		}

		private void OnWeaponTab(WeaponBaseDescription weaponBaseDescription)
		{
		}

		private void OnBattlePassRewardsTab()
		{
		}

		private void OnPackTab(ShopPackDescription shopPackDescription, SkinCenterTab previousTab)
		{
		}

		private LocalizedString GetTabTitle(SkinCenterTab tab)
		{
			return null;
		}

		private LocalizedString GetNavigationTabTitle(SkinCenterNavigationTabs navigationTab)
		{
			return null;
		}

		private CharacterColorTabDescription GetColorTab(SkinCenterTab.CharacterWithColor characterColor)
		{
			return null;
		}
	}
}
