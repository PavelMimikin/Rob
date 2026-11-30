using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Inputs;
using Models.References.ShopPack;

namespace Game.Global.SkinCenter.UI.Models
{
	public class SkinCenterShopPacksModel
	{
		[CompilerGenerated]
		private readonly List<SetPackModel> _003CSetPacks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<ShopPackDescription> _003CPacks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputModel _003CCosmeticTooltipInput_003Ek__BackingField;

		public FeaturedPackModel FeaturedPack { get; set; }

		public long FeaturedChangeTs { get; set; }

		public List<SetPackModel> SetPacks
		{
			[CompilerGenerated]
			get
			{
				return _003CSetPacks_003Ek__BackingField;
			}
		}

		public List<ShopPackDescription> Packs
		{
			[CompilerGenerated]
			get
			{
				return _003CPacks_003Ek__BackingField;
			}
		}

		public ShopPackDescription SelectedPack { get; set; }

		public InputModel CosmeticTooltipInput
		{
			[CompilerGenerated]
			get
			{
				return _003CCosmeticTooltipInput_003Ek__BackingField;
			}
		}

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
}
