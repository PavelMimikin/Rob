using System.Collections.Generic;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.Utils.Collections;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	public class SkinCenterLocalization : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private WeaponTypeTitles[] _weaponTypes;

		[SerializeField]
		private CharacterGroupTitles[] _characterTypes;

		private readonly Dictionary<SkinCenterWeaponType, LocalizedString> _weaponDict;

		private readonly Dictionary<SkinCenterCharacterType, LocalizedString> _characterDict;

		[field: SerializeField]
		public LocalizedString Emotions { get; private set; }

		[field: SerializeField]
		public LocalizedString Cars { get; private set; }

		[field: SerializeField]
		public LocalizedString Helicopters { get; private set; }

		[field: Header("Tabs")]
		[field: SerializeField]
		public LocalizedString CharactersTab { get; private set; }

		[field: SerializeField]
		public LocalizedString VehiclesTab { get; private set; }

		[field: SerializeField]
		public LocalizedString WeaponsTab { get; private set; }

		[field: SerializeField]
		public LocalizedString PacksTab { get; private set; }

		[field: SerializeField]
		public LocalizedString BattlePassTab { get; private set; }

		[field: Header("Requirements")]
		[field: SerializeField]
		public LocalizedString CustomizationIsUnavailable { get; private set; }

		[field: Header("Back hint")]
		[field: SerializeField]
		public LocalizedString BackHintText { get; private set; }

		[field: SerializeField]
		public LocalizedString CloseHintText { get; private set; }

		[field: Header("Modal Vehicle Respawn Attention")]
		[field: SerializeField]
		public LocalizedString ModalVehicleRespawnTitle { get; private set; }

		[field: SerializeField]
		public Text ModalVehicleRespawnDescriptionText { get; private set; }

		[field: Header("Modal Confirm Buy Pack")]
		[field: SerializeField]
		public LocalizedString NotEnoughCoins { get; private set; }

		[field: SerializeField]
		public Text ShopLockedNotification { get; private set; }

		[field: Header("Modal Confirm Buy Shop Pack")]
		[field: SerializeField]
		public LocalizedString ModalBuyShopPackTitle { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly ModalBuyShopPackDescription { get; private set; }

		[field: SerializeField]
		public Text<string, Money>.ReadOnly ModalBuyShopPackPartsDescription { get; private set; }

		[field: Header("Modal Shop Pack Purchased")]
		[field: SerializeField]
		public Text<string>.ReadOnly ShopPackPurchasedDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ShopPackPurchasedGoToRewards { get; private set; }

		[field: SerializeField]
		public Text<Money>.ReadOnly BuyText { get; private set; }

		[field: Header("Cosmetic plate")]
		[field: SerializeField]
		public Text CosmeticTooltipTitle { get; private set; }

		[field: SerializeField]
		public Text CosmeticTooltipDescription { get; private set; }

		public ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, LocalizedString> WeaponTypes { get; private set; }

		public ReadOnlyDictionaryNonAlloc<SkinCenterCharacterType, LocalizedString> CharacterTypes { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
