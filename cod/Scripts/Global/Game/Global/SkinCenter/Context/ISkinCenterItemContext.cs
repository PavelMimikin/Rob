using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context
{
	public interface ISkinCenterItemContext : ISkinCenterSelectableContext, ISkinCenterHoverContext
	{
		ISkinCenterCellViewDescription Cell { get; }

		SkinCenterCellSizesViewDescription.CellDescription CellDescription { get; }

		RarityItem Rarity { get; }

		bool Selected { get; }

		bool Confirmed { get; }

		bool NeedAchievement { get; }

		bool NeedImprisonment { get; }

		bool NeedPack { get; }

		bool NeedBattlePass { get; }

		bool NeedDebt { get; }

		bool IsOwned { get; }

		int Index { get; }

		LocalizedString Name { get; }

		bool HasParts { get; }

		int OwnedParts { get; }

		int MaxParts { get; }

		bool HasCoins { get; }

		Money Coins { get; }

		int NewlyUnlockedCount { get; }

		Sprite GetEmptyIconBySexData(CharacterSexDescription sexData);

		Sprite GetIconBySexData(CharacterSexDescription sexData);
	}
}
