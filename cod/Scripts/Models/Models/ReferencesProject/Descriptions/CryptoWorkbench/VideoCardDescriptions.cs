using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CryptoFarm;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CryptoWorkbench
{
	public static class VideoCardDescriptions
	{
		private static readonly Enum<VideoCardDescription> _enum;

		[CompilerGenerated]
		private static readonly VideoCardDescription _003CCard1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VideoCardDescription _003CBrokenCard_003Ek__BackingField;

		public static ReadOnlyEnum<VideoCardDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static VideoCardDescription Card1
		{
			[CompilerGenerated]
			get
			{
				return _003CCard1_003Ek__BackingField;
			}
		}

		public static VideoCardDescription BrokenCard
		{
			[CompilerGenerated]
			get
			{
				return _003CBrokenCard_003Ek__BackingField;
			}
		}

		private static VideoCardDescription New(string id, int resource, int power, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
