using Core.Updater;
using Framework.Core.Now;
using Framework.Replication.EnumItem;
using Game.Common;
using Game.Global.Debt;
using Game.Global.ImprisonmentYears;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;
using Models.Models.Achievement;
using Models.References.Achievement;
using Models.References.BattlePass;
using Models.References.Car;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterInfoViewUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterInfoView _view;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears;

		private readonly AchievementsModel _achievementsModel;

		private readonly DebtPaidByClientModel _debtPaidModel;

		private readonly SkinCenterShopPacksModel _shopPacksModel;

		private readonly INow _now;

		private readonly bool _isBattlePassAvailable;

		private readonly string _debtNotification;

		private readonly Text<Money> _buyText;

		private AchievementDescription _lastAchievementInInfoBox;

		private IEnumItem _lastBattlePassSkin;

		private BattlePassDescription _lastBattlePass;

		private bool _canGoToBattlePassReward;

		public SkinCenterInfoViewUpdater(SkinCenterDialogModel dialogModel, IImprisonmentYearsReadonlyModel imprisonmentYears, AchievementsModel achievementsModel, DebtPaidByClientModel debtPaidModel, SkinCenterShopPacksModel shopPacksModel, INow now, bool isBattlePassAvailable, SkinCenterInfoView view, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void Hide()
		{
		}

		private void ShowByCharacterTab(CharacterTabDescription characterTab)
		{
		}

		private void ShowByCharacterTabWithTattoo(CharacterTabDescription characterTab)
		{
		}

		private void ShowByEmotionTab(EmotionSlotDescription emotionSlotDescription)
		{
		}

		private void ShowByCarTab(CarSlotDescription carSlotDescription)
		{
		}

		private void ShowByHelicopterTab(HelicopterSlotDescription helicopterSlotDescription)
		{
		}

		private void ShowByWeaponTab(WeaponBaseDescription weaponBaseDescription)
		{
		}

		private void UpdateName(LocalizedString name)
		{
		}

		private void UpdatePriceButtons(ITemporaryIdentified skin, int priceToBuy, bool isDebtReward)
		{
		}

		private bool CanGoToBattlePassReward(IEnumItem skin)
		{
			return false;
		}

		private void SetBuyText(LocalizedString text)
		{
		}

		private void UpdateAvailability(ITemporaryIdentified skin, int price, bool isDebtReward)
		{
		}

		private void UpdateTattooButtons(bool isActive, int availableCount = 0, int count = 0)
		{
		}
	}
}
