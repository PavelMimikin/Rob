using Game.Common;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.References.BattlePass;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.BattlePass
{
	public static class BattlePassRewardViewExtensions
	{
		public static BattlePassRewardView.SizeState GetSize(this BattlePassPremiumRewardDescription reward)
		{
			return BattlePassRewardView.SizeState.Size1x1;
		}

		public static bool TryGetSkinCenterTab(this BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, SkinCenterModel skinCenterModel, out SkinCenterTab tab)
		{
			tab = null;
			return false;
		}

		private static EmotionSlotDescription GetEmotionSlot(EmotionDescription emotion, SkinCenterModel skinCenterModel)
		{
			return null;
		}

		public static BattlePassRewardView.SizeState GetSize(this BattlePassFreeRewardDescription reward)
		{
			return BattlePassRewardView.SizeState.Size1x1;
		}

		public static LocalizedString GetName(this BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public static LocalizedString GetDescription(this BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public static LocalizedString GetName(this BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public static bool TryGetDescription(this BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent, out LocalizedString description)
		{
			description = null;
			return false;
		}

		public static Sprite GetIcon(this BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public static RarityItem GetRarity(this BattlePassFreeRewardDescription reward, GlobalScreenContent globalScreenContent)
		{
			return RarityItem.NoRare;
		}

		public static Sprite GetIcon(this BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public static RarityItem GetRarity(this BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent)
		{
			return RarityItem.NoRare;
		}

		public static BattlePassRewardView.IconFitState GetIconFit(this BattlePassFreeRewardDescription reward)
		{
			return BattlePassRewardView.IconFitState.Native;
		}

		private static bool IsWeapon(this BattlePassFreeRewardDescription reward)
		{
			return false;
		}

		public static ISkinCenterCellViewDescription GetSkinCell(this BattlePassPremiumRewardDescription reward, CharacterSexDescription sex, GlobalScreenContent globalScreenContent)
		{
			return null;
		}
	}
}
