using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.Context;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterContextsModel
	{
		[CompilerGenerated]
		private readonly List<SkinCenterItemsGroupModel> _003CItemGroups_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<ISkinCenterItemContext> _003CItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<ISkinCenterColorContext> _003CPrimaryColor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<ISkinCenterColorContext> _003CSecondaryColor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<ISkinCenterColorContext> _003CTertiaryColor_003Ek__BackingField;

		public List<SkinCenterItemsGroupModel> ItemGroups
		{
			[CompilerGenerated]
			get
			{
				return _003CItemGroups_003Ek__BackingField;
			}
		}

		public List<ISkinCenterItemContext> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public List<ISkinCenterColorContext> PrimaryColor
		{
			[CompilerGenerated]
			get
			{
				return _003CPrimaryColor_003Ek__BackingField;
			}
		}

		public List<ISkinCenterColorContext> SecondaryColor
		{
			[CompilerGenerated]
			get
			{
				return _003CSecondaryColor_003Ek__BackingField;
			}
		}

		public List<ISkinCenterColorContext> TertiaryColor
		{
			[CompilerGenerated]
			get
			{
				return _003CTertiaryColor_003Ek__BackingField;
			}
		}

		public void Clear()
		{
		}
	}
}
