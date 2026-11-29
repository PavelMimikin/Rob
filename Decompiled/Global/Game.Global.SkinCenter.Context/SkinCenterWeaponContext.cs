using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context;

public class SkinCenterWeaponContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
{
	private readonly GlobalModel _globalModel;

	private readonly SkinCenterDialogModel _dialogModel;

	private readonly WeaponBaseDescription _weaponBaseDescription;

	private readonly WeaponSkinViewDescriptions _viewDescriptions;

	private readonly WeaponBaseViewDescription _weaponBasesViewDescription;

	private readonly TemporaryEnumValue<WeaponSkinDescription> _model;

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

	public SkinCenterWeaponContext(GlobalModel globalModel, SkinCenterDialogModel dialogModel, WeaponBaseDescription weaponBaseDescription, WeaponSkinViewDescriptions viewDescriptions, WeaponBaseViewDescription weaponBasesViewDescription, TemporaryEnumValue<WeaponSkinDescription> model, SkinCenterCellSizesViewDescription.CellDescription cellDescription)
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
