using System.Runtime.CompilerServices;
using Models.References.Inventory;
using UnityEngine.Localization;

namespace Game.Global.UI
{
	public class SimpleTooltipContext : ITooltipContext
	{
		[CompilerGenerated]
		private readonly LocalizedString _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RarityItem _003CRarity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocalizedString _003CDescription_003Ek__BackingField;

		public LocalizedString Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public RarityItem Rarity
		{
			[CompilerGenerated]
			get
			{
				return _003CRarity_003Ek__BackingField;
			}
		}

		public LocalizedString Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public SimpleTooltipContext(LocalizedString name, RarityItem rarity, LocalizedString description)
		{
		}
	}
}
