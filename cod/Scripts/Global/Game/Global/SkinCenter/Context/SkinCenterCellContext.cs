using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.Context
{
	public class SkinCenterCellContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
	{
		private readonly ITemporaryIdentified _model;

		private readonly string _id;

		private readonly CustomizerViewDescription _customizerViewDescription;

		[CompilerGenerated]
		private readonly ISkinCenterCellViewDescription _003CCell_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterCellSizesViewDescription.CellDescription _003CCellDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNeedImprisonment_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNeedAchievement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNeedPack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNeedBattlePass_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNeedDebt_003Ek__BackingField;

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

		public bool NeedImprisonment
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedImprisonment_003Ek__BackingField;
			}
		}

		public bool NeedAchievement
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedAchievement_003Ek__BackingField;
			}
		}

		public bool NeedPack
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedPack_003Ek__BackingField;
			}
		}

		public bool NeedBattlePass
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedBattlePass_003Ek__BackingField;
			}
		}

		public bool NeedDebt
		{
			[CompilerGenerated]
			get
			{
				return _003CNeedDebt_003Ek__BackingField;
			}
		}

		public RarityItem Rarity
		{
			get
			{
				return RarityItem.NoRare;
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

		public bool IsClicked { get; set; }

		public bool IsBeganHover { get; set; }

		public bool Selected
		{
			get
			{
				return false;
			}
		}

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

		public int NewlyUnlockedCount
		{
			get
			{
				return 0;
			}
		}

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
}
