using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Identified;
using Framework.Replication.EnumItem;
using Game.Common;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.References.Achievement;
using Models.References.Emotion;
using Models.References.GlobalProgression;
using UI;
using UnityEngine.Localization;

namespace Game.Global.Achievement
{
	public static class AchievementRules
	{
		public static List<ValueTuple<string, string>> GetAchievementNotifications(AchievementDescription achievementDescription, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		private static void FillSkinCenterRewardList<T, V>(IReadOnlyList<T> rewards, SkinCenterCellViewDescriptions<T, V> skinCenterCellViewDescriptions, [TupleElementNames(new string[] { "text", "colorText" })] List<ValueTuple<string, string>> resultList, Text commonTextLocalizedString) where T : IIdentified where V : ISkinCenterCellViewDescription
		{
		}

		public static void GetSkinCenterTarget(ImprisonmentAwardItemDescription reward, SkinCenterModel skinCenterModel, out SkinCenterTab tab, out string itemId)
		{
			tab = null;
			itemId = null;
		}

		public static LocalizedString GetSkinCenterRewardName(SkinCenterTab tab, string itemId, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		private static EmotionSlotDescription GetEmotionSlot(EmotionDescription emotion, SkinCenterModel skinCenterModel)
		{
			return null;
		}

		public static void MarkAchievementRewardsAsNewlyUnlocked(AchievementDescription achievement, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel)
		{
		}

		private static void FillSkinRewardsToPrefs<T>(IReadOnlyList<T> rewards, UnlockedSkinsCategoryPrefsModel<T> unlockedSkinsPrefsModel) where T : EnumItem
		{
		}
	}
}
