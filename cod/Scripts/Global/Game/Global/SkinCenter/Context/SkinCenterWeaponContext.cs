using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using Models.References.Weapon;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context
{
	public class SkinCenterWeaponContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
	{
		private readonly GlobalModel _globalModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly WeaponBaseDescription _weaponBaseDescription;

		private readonly WeaponSkinViewDescriptions _viewDescriptions;

		private readonly WeaponBaseViewDescription _weaponBasesViewDescription;

		private readonly TemporaryEnumValue<WeaponSkinDescription> _model;

		[CompilerGenerated]
		private readonly SkinCenterCellSizesViewDescription.CellDescription _003CCellDescription_003Ek__BackingField;

		public ISkinCenterCellViewDescription Cell
		{
			get
			{
				return null;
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

		public bool IsOwned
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
			get
			{
				return default(Money);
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

		public int NewlyUnlockedCount
		{
			get
			{
				return 0;
			}
		}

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
}
