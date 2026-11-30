using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Barter;

namespace Models.ReferencesProject.Descriptions.Barter
{
	public static class BarterTraderDescriptions
	{
		private static readonly Enum<BarterTraderDescription> _enum;

		[CompilerGenerated]
		private static readonly BarterTraderDescription _003CDefault_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BarterTraderDescription _003CCity_003Ek__BackingField;

		public static ReadOnlyEnum<BarterTraderDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BarterTraderDescription Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		public static BarterTraderDescription City
		{
			[CompilerGenerated]
			get
			{
				return _003CCity_003Ek__BackingField;
			}
		}

		private static BarterTraderDescription New(string id, IReadOnlyList<BarterRecipeDescription> recipes)
		{
			return null;
		}
	}
}
