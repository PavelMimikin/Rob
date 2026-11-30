using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Models;
using Models.Models.BattleCharacter;
using Models.Models.OwnedItemsModel;
using Models.Models.PlayerBattle;
using Models.References.GlobalProgression;
using Models.References.Tattoo;

namespace Models.Utils.Extensions
{
	public static class ImprisonmentAwardExtensions
	{
		public static ReadOnlyEnum<ImprisonmentAwardSetDescription> CreateEnum(global::Models.Models.References references)
		{
			return null;
		}

		private static void FillSetItems(global::Models.Models.References references, TattooDescription tattooDescription, Dictionary<int, List<ImprisonmentAwardItemDescription>> setDict)
		{
		}

		private static void AddSkins<TSkin>(ReadOnlyEnum<TSkin> skins, Func<TSkin, int> requiredYearsFunc, int startYears, int endYears, Dictionary<int, List<ImprisonmentAwardItemDescription>> setDict, Func<TSkin, bool> skipCondition) where TSkin : class, IEnumItem
		{
		}

		private static List<ImprisonmentAwardItemDescription> GetList(Dictionary<int, List<ImprisonmentAwardItemDescription>> setDict, int requiredYears)
		{
			return null;
		}

		public static IEnumItem ClaimItem(ImprisonmentAwardItemDescription itemDescription, BattleCharacterModel battleCharacterModel, TattooDescription tattooDescription)
		{
			return null;
		}

		private static TSkin ClaimItem<TSkin>(IOwnedItemsModel<TSkin> ownedItemsModel, TSkin skin) where TSkin : class
		{
			return null;
		}

		private static void ClaimTattoo(BattleCharacterModel battleCharacterModel, TattooDescription tattooDescription)
		{
		}

		public static bool IsAllItemsClaimed(ImprisonmentAwardSectionDescription sectionDescription, PlayerBattleModel playerBattleModel, TattooDescription tattooDescription)
		{
			return false;
		}

		public static bool IsItemClaimed(ImprisonmentAwardItemDescription itemDescription, PlayerBattleModel playerBattleModel, TattooDescription tattooDescription)
		{
			return false;
		}

		private static bool IsItemClaimed<TSkin>(IOwnedItemsModel<TSkin> ownedItemsModel, TSkin skin)
		{
			return false;
		}

		public static bool TryGetNextSetItem(ReadOnlyEnum<ImprisonmentAwardSetDescription> awardSets, int claimedYears, out ImprisonmentAwardSectionDescription sectionDescription, out TattooDescription tattooDescription)
		{
			sectionDescription = null;
			tattooDescription = null;
			return false;
		}

		public static ValueTuple<ImprisonmentAwardItemDescription, ImprisonmentAwardItemDescription> GetItemsForIndex(int index, ImprisonmentAwardSectionDescription sectionDescription)
		{
			return default(ValueTuple<ImprisonmentAwardItemDescription, ImprisonmentAwardItemDescription>);
		}
	}
}
