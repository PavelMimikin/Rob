using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.Models.Achievement;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context
{
	public class SkinCenterCarsContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
	{
		private readonly GlobalModel _globalModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly CarSlotDescription _slotDescription;

		private readonly CarSkinViewDescriptions _viewDescriptions;

		private readonly TemporaryEnumValue<CarDescription> _model;

		private readonly AchievementsModel _achievementsModel;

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

		public SkinCenterCarsContext(GlobalModel globalModel, SkinCenterDialogModel dialogModel, CarSlotDescription slotDescription, CarSkinViewDescriptions viewDescriptions, TemporaryEnumValue<CarDescription> model, SkinCenterCellSizesViewDescription.CellDescription cellDescription, AchievementsModel achievementsModel)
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
