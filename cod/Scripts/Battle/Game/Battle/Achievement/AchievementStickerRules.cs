using System.Collections.Generic;
using Core;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Game.Global.SkinCenter;
using Models.Models.PlayerBattle;
using Models.References.GlobalProgression;

namespace Game.Battle.Achievement
{
	public static class AchievementStickerRules
	{
		public static AchievementSticker[] CreateStickers(AchievementStickerView[] views)
		{
			return null;
		}

		public static bool IsRewardClaimed(AchievementSticker sticker, PlayerBattleModel playerBattleModel)
		{
			return false;
		}

		public static AchievementSticker GetSticker(AchievementSticker[] stickers, string id)
		{
			return null;
		}

		public static ImprisonmentAwardItemDescription GetReward(AchievementSticker sticker, SkinCenterModel skinCenterModel)
		{
			return null;
		}

		private static AchievementSticker CreateSticker(AchievementStickerView view)
		{
			return null;
		}

		private static void AddReward<T>(AchievementStickerView view, IdentifiedProperty<T> property, ReadOnlyEnum<T> skins, List<string> ids, List<ImprisonmentAwardItemDescription> rewards) where T : class, IEnumItem
		{
		}
	}
}
