using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context;

public class SkinCenterCellContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
{
	private readonly ITemporaryIdentified _model;

	private readonly string _id;

	private readonly CustomizerViewDescription _customizerViewDescription;

	public ISkinCenterCellViewDescription Cell { get; }

	public SkinCenterCellSizesViewDescription.CellDescription CellDescription { get; }

	public bool NeedImprisonment { get; }

	public bool NeedAchievement { get; }

	public bool NeedPack { get; }

	public bool NeedBattlePass { get; }

	public bool NeedDebt { get; }

	public RarityItem Rarity => RarityItem.NoRare;

	public bool Confirmed => false;

	public bool IsOwned => false;

	public bool IsClicked { get; set; }

	public bool IsBeganHover { get; set; }

	public bool Selected => false;

	public int Index => 0;

	public LocalizedString Name => null;

	public bool HasParts => false;

	public int OwnedParts => 0;

	public int MaxParts => 0;

	public bool HasCoins => false;

	public Money Coins => default;

	public int NewlyUnlockedCount => 0;

	public SkinCenterCellContext(ITemporaryIdentified model, string id, ISkinCenterCellViewDescription cellViewDescription, CustomizerViewDescription customizerViewDescription, SkinCenterCellSizesViewDescription.CellDescription cellDescription, bool needImprisonment, bool needAchievement, bool needPack, bool needBattlePass, bool needDebt)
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
