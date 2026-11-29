using System.Collections.Generic;
using Game.Battle.Inputs;
using Models.References.ShopPack;

namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterShopPacksModel
{
	public FeaturedPackModel FeaturedPack { get; set; }

	public long FeaturedChangeTs { get; set; }

	public List<SetPackModel> SetPacks { get; }

	public List<ShopPackDescription> Packs { get; }

	public ShopPackDescription SelectedPack { get; set; }

	public InputModel CosmeticTooltipInput { get; }

	public bool IsLoading { get; private set; }

	public int LoadVersion { get; private set; }

	public void ReloadData()
	{
	}

	public void SetLoaded()
	{
	}

	public void RemoveExpired(long now)
	{
	}

	public bool Contains(ShopPackDescription pack)
	{
		return false;
	}
}
