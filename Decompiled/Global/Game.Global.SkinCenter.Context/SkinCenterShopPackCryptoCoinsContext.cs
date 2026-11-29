using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context;

public class SkinCenterShopPackCryptoCoinsContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
{
	private readonly SkinCenterShopPackPreviewModel _previewModel;

	private readonly string _id;

	public ISkinCenterCellViewDescription Cell { get; }

	public SkinCenterCellSizesViewDescription.CellDescription CellDescription { get; }

	public RarityItem Rarity => RarityItem.NoRare;

	public bool Selected => false;

	public bool Confirmed => false;

	public bool NeedImprisonment => false;

	public bool NeedAchievement => false;

	public bool NeedPack => false;

	public bool NeedBattlePass => false;

	public bool NeedDebt => false;

	public bool IsOwned => false;

	public bool IsClicked { get; set; }

	public bool IsBeganHover { get; set; }

	public int Index => 0;

	public LocalizedString Name => null;

	public bool HasParts => false;

	public int OwnedParts => 0;

	public int MaxParts => 0;

	public bool HasCoins => false;

	public Money Coins { get; }

	public int NewlyUnlockedCount => 0;

	public SkinCenterShopPackCryptoCoinsContext(SkinCenterShopPackPreviewModel previewModel, string id, int cryptoCoins, ISkinCenterCellViewDescription cellViewDescription, SkinCenterCellSizesViewDescription.CellDescription cellDescription)
	{
	}

	public Sprite GetEmptyIconBySexData(CharacterSexDescription sexData)
	{
		return null;
	}

	public Sprite GetIconBySexData(CharacterSexDescription sexData)
	{
		return null;
	}

	public void OnSelect()
	{
	}

	public void OnBeginHover()
	{
	}
}
