using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Inventory;
using Models.Models.BattleCharacter;
using Models.Models.Cash;
using Models.Models.InventoryModel;
using Models.Models.Roulette;
using Models.References.Roulette;

namespace Models.Utils.Extensions.Roulette
{
	public static class RouletteRules
	{
		public const int AnalyticsGroupCount = 5;

		private static readonly SmallItemSlotsSearchResult _smallItemSlotsSearchResult;

		private static readonly bool[] _inventoryMask;

		public static RoulettePhaseDescription NextPhase(RoulettePhaseDescription phase)
		{
			return null;
		}

		public static bool IsPhaseFinished(this RouletteModel model, long now)
		{
			return false;
		}

		public static bool TryFindInventorySlotsForChip(int amount, IInventoryModel inventoryModel, RouletteChipDescription chipDescription, out SmallItemSlotsSearchResult smallItemSlotsSearchResult)
		{
			smallItemSlotsSearchResult = null;
			return false;
		}

		public static void AddChipItems(IInventoryModel inventoryModel, RouletteChipDescription chipDescription, SmallItemSlotsSearchResult searchResult)
		{
		}

		public static void AddChipsToInventory(BattleCharacterModel battleCharacter, Span<int> chipsReward, bool withNotification, out int restReward)
		{
			restReward = default(int);
		}

		public static void CalculateRewards(RouletteModel model, HashSet<RouletteBetDescription> winningBets, Dictionary<int, int> rewardByCharacter)
		{
		}

		private static int CalculateReward(RouletteBetDescription betDescription, [In][IsReadOnly] ref Span<int> betValues)
		{
			return 0;
		}

		private static int CalculateChipsValue([In][IsReadOnly] ref Span<int> betValues)
		{
			return 0;
		}

		public static void ConvertToChips(int value, Span<int> chipValues)
		{
		}

		public static bool CheckPickupChipsToInventory(IInventoryModel inventoryModel, [In][IsReadOnly] ref Span<int> betValues)
		{
			return false;
		}

		public static bool HasSpaceForAnyReward(IInventoryModel inventoryModel, [In][IsReadOnly] ref Span<int> chipValues)
		{
			return false;
		}

		public static bool HasBets(this RouletteModel model)
		{
			return false;
		}

		public static void GetBetGroupValues(int characterId, RouletteModel model, Span<int> betGroupValues)
		{
		}

		private static int GetAnalyticsGroupIndex(RouletteBetDescription betDescription)
		{
			return 0;
		}

		public static bool CheckBetLimit(int characterId, RouletteModel model, RouletteBetDescription betDescription, RouletteChipDescription chipDescription, int amount)
		{
			return false;
		}

		private static bool CheckBetValueAndChipAmount(int value, int amount)
		{
			return false;
		}

		public static bool HasUnpickedReward(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		public static bool HasEnoughReward(BattleCharacterModel battleCharacter, int requestedReward)
		{
			return false;
		}

		public static void SetUnpickedReward(BattleCharacterModel battleCharacter, int reward)
		{
		}

		public static int GetUnpickedReward(BattleCharacterModel battleCharacter)
		{
			return 0;
		}

		public static void DecUnpickedReward(BattleCharacterModel battleCharacter, int requestedReward)
		{
		}

		public static bool CanSellChips(IInventoryModel inventory, RouletteChipDescription chipDescription, int amount, out InventorySearchResult paySearchResult, out SmallItemSlotsSearchResult searchResult)
		{
			paySearchResult = null;
			searchResult = null;
			return false;
		}

		public static bool CanBuyChips(IInventoryModel inventory, RouletteChipDescription chipDescription, int amount, out InventorySearchResult paySearchResult, out SmallItemSlotsSearchResult searchResult)
		{
			paySearchResult = null;
			searchResult = null;
			return false;
		}
	}
}
