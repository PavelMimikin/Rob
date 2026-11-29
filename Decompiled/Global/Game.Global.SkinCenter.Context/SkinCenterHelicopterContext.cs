using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context;

public class SkinCenterHelicopterContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
{
	private readonly GlobalModel _globalModel;

	private readonly SkinCenterDialogModel _dialogModel;

	private readonly HelicopterSlotDescription _slotDescription;

	private readonly HelicopterSkinViewDescriptions _viewDescriptions;

	private readonly TemporaryEnumValue<HelicopterDescription> _model;

	public ISkinCenterCellViewDescription Cell => null;

	public SkinCenterCellSizesViewDescription.CellDescription CellDescription { get; }

	public RarityItem Rarity => RarityItem.NoRare;

	public bool Selected => false;

	public bool Confirmed => false;

	public bool IsOwned => false;

	public bool NeedDebt => false;

	public bool IsClicked { get; set; }

	public bool IsBeganHover { get; set; }

	public int Index => 0;

	public LocalizedString Name => null;

	public bool HasParts => false;

	public int OwnedParts => 0;

	public int MaxParts => 0;

	public bool HasCoins => false;

	public Money Coins => default;

	public bool NeedImprisonment => false;

	public bool NeedAchievement => false;

	public bool NeedPack => false;

	public bool NeedBattlePass => false;

	public int NewlyUnlockedCount => 0;

	public SkinCenterHelicopterContext(GlobalModel globalModel, SkinCenterDialogModel dialogModel, HelicopterSlotDescription slotDescription, HelicopterSkinViewDescriptions viewDescriptions, TemporaryEnumValue<HelicopterDescription> model, SkinCenterCellSizesViewDescription.CellDescription cellDescription)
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
