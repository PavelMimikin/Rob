using System;
using System.Collections.Generic;
using Framework.Replication.EnumItem;
using Models.Models.OwnedItemsModel;
using Models.Models.PlayerBattle;
using Models.References.Debt;

namespace Models.Utils.Extensions
{
	public static class DebtRewardExtensions
	{
		public static ValueTuple<int, List<IEnumItem>> GrantRewards(IReadOnlyList<DebtRewardItemDescription> rewards, PlayerBattleModel playerBattleModel)
		{
			return default(ValueTuple<int, List<IEnumItem>>);
		}

		private static TSkin ClaimItem<TSkin>(IOwnedItemsModel<TSkin> ownedItemsModel, TSkin skin) where TSkin : class
		{
			return null;
		}
	}
}
