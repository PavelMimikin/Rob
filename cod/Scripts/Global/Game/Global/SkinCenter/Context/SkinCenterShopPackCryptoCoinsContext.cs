using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context
{
	public class SkinCenterShopPackCryptoCoinsContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
	{
		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly string _id;

		[CompilerGenerated]
		private readonly ISkinCenterCellViewDescription _003CCell_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterCellSizesViewDescription.CellDescription _003CCellDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Money _003CCoins_003Ek__BackingField;

		public ISkinCenterCellViewDescription Cell
		{
			[CompilerGenerated]
			get
			{
				return _003CCell_003Ek__BackingField;
			}
		}

		public SkinCenterCellSizesViewDescription.CellDescription CellDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CCellDescription_003Ek__BackingField;
			}
		}

		public RarityItem Rarity
		{
			get
			{
				return RarityItem.NoRare;
			}
		}

		public bool Selected
		{
			get
			{
				return false;
			}
		}

		public bool Confirmed
		{
			get
			{
				return false;
			}
		}

		public bool NeedImprisonment
		{
			get
			{
				return false;
			}
		}

		public bool NeedAchievement
		{
			get
			{
				return false;
			}
		}

		public bool NeedPack
		{
			get
			{
				return false;
			}
		}

		public bool NeedBattlePass
		{
			get
			{
				return false;
			}
		}

		public bool NeedDebt
		{
			get
			{
				return false;
			}
		}

		public bool IsOwned
		{
			get
			{
				return false;
			}
		}

		public bool IsClicked { get; set; }

		public bool IsBeganHover { get; set; }

		public int Index
		{
			get
			{
				return 0;
			}
		}

		public LocalizedString Name
		{
			get
			{
				return null;
			}
		}

		public bool HasParts
		{
			get
			{
				return false;
			}
		}

		public int OwnedParts
		{
			get
			{
				return 0;
			}
		}

		public int MaxParts
		{
			get
			{
				return 0;
			}
		}

		public bool HasCoins
		{
			get
			{
				return false;
			}
		}

		public Money Coins
		{
			[CompilerGenerated]
			get
			{
				return _003CCoins_003Ek__BackingField;
			}
		}

		public int NewlyUnlockedCount
		{
			get
			{
				return 0;
			}
		}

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
}
