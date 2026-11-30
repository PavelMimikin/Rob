using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Debt;
using Game.Global.ImprisonmentYears;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.Models.Achievement;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.ShopPack;
using Models.References.Weapon;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterDialogContextsModelUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly SkinCenterCellSizesViewDescription _cellSizesViewDescription;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears;

		private readonly AchievementsModel _achievementsModel;

		private readonly DebtPaidByClientModel _debtPaidModel;

		private readonly SkinCenterShopPacksModel _shopPacksModel;

		private readonly INow _now;

		private const string _cryptoCoinsIdPrefix = "cryptoCoins_";

		private SkinCenterTab _lastTab;

		private CharacterSexDescription _lastSex;

		private CharacterSexDescription _lastPreviewSex;

		private int _lastShopPacksLoadVersion;

		private string _firstShopPackItemId;

		[TupleElementNames(new string[] { "index", "context" })]
		private readonly List<ValueTuple<int, ISkinCenterItemContext>> _listToSort;

		public SkinCenterDialogContextsModelUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, GlobalScreenContent globalScreenContent, SkinCenterCellSizesViewDescription cellSizesViewDescription, IImprisonmentYearsReadonlyModel imprisonmentYears, AchievementsModel achievementsModel, DebtPaidByClientModel debtPaidModel, SkinCenterShopPacksModel shopPacksModel, INow now)
		{
		}

		public void Update()
		{
		}

		private void SortContexts()
		{
		}

		private void UpdateByNavigationTab(SkinCenterNavigationTabs navigationTab)
		{
		}

		private void AddCharacterGroups()
		{
		}

		private void AddEmotionGroup()
		{
		}

		private void AddCarGroup()
		{
		}

		private void AddHelicopterGroup()
		{
		}

		private void AddWeaponGroup()
		{
		}

		private bool CanDisplay(ITemporaryIdentified model, string id, out bool needPack, out bool needBattlePass)
		{
			needPack = default(bool);
			needBattlePass = default(bool);
			return false;
		}

		private bool NeedDebt(ISkinCenterCellViewDescription cell)
		{
			return false;
		}

		private void UpdateByCharacterTab(CharacterTabDescription characterTab)
		{
		}

		private void AddColorContexts(CharacterColorTabDescription primaryColor, List<ISkinCenterColorContext> colorsContextList)
		{
		}

		private void UpdateByEmotionTab(EmotionSlotDescription emotionSlot)
		{
		}

		private void UpdateByCarTab(CarSlotDescription carSlot)
		{
		}

		private void UpdateByHelicopterTab(HelicopterSlotDescription helicopterSlot)
		{
		}

		private void UpdateByWeaponTab(WeaponBaseDescription weaponBaseDescription)
		{
		}

		private void UpdateByPackPreviewTab(ShopPackDescription description, bool keepSelectedItem)
		{
		}

		private string GetRequestedShopPackItemId(SkinCenterShopPackPreviewModel previewModel, string requestedId)
		{
			return null;
		}

		private string GetSelectedShopPackItemId(SkinCenterShopPackPreviewModel previewModel, string selectedId, SkinCenterTab selectedItemTab)
		{
			return null;
		}

		private void AddCryptoCoinsShopPackItemContext(ShopPackItemDescription item, int index)
		{
		}

		private void AddShopPackItemContext(ShopPackItemDescription item)
		{
		}

		private void AddCharacterShopPackItemContext(CharacterTabDescription characterTab, string cellId)
		{
		}

		private bool TryGetSexCharacterTab(CharacterTabDescription characterTab, string id, CharacterSexDescription sex, out CharacterTabDescription sexCharacterTab)
		{
			sexCharacterTab = null;
			return false;
		}

		private void AddWeaponShopPackItemContext(ShopPackItemDescription item)
		{
		}

		private void AddEmotionShopPackItemContext(ShopPackItemDescription item)
		{
		}

		private void AddCarShopPackItemContext(ShopPackItemDescription item)
		{
		}

		private void AddHelicopterShopPackItemContext(ShopPackItemDescription item)
		{
		}

		private void AddShopPackItemContext(SkinCenterTab itemTab, string id, ITemporaryIdentified ownershipModel, ISkinCenterCellViewDescription cell, SkinCenterCellSizesViewDescription.CellDescription cellDescription)
		{
		}
	}
}
