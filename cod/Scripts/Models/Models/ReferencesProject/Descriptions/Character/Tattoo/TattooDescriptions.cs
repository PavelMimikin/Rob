using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Tattoo;

namespace Models.ReferencesProject.Descriptions.Character.Tattoo
{
	public static class TattooDescriptions
	{
		private static readonly Enum<TattooDescription> _enum;

		[CompilerGenerated]
		private static readonly TattooDescription _003CNoTattoo_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TattooDescription _003CSet0_003Ek__BackingField;

		public static ReadOnlyEnum<TattooDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TattooDescription NoTattoo
		{
			[CompilerGenerated]
			get
			{
				return _003CNoTattoo_003Ek__BackingField;
			}
		}

		public static TattooDescription Set0
		{
			[CompilerGenerated]
			get
			{
				return _003CSet0_003Ek__BackingField;
			}
		}

		private static TattooDescription New(string id, bool isAvailable, bool isHidden, IReadOnlyList<int> gradeImprisonmentYears, bool noTattoo = false)
		{
			return null;
		}
	}
}
