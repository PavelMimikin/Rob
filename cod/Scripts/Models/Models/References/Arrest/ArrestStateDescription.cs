using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Arrest
{
	public class ArrestStateDescription : EnumItem
	{
		private static readonly Enum<ArrestStateDescription> _enum;

		[CompilerGenerated]
		private static readonly ArrestStateDescription _003CHandcuff_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ArrestStateDescription _003CArresting_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ArrestStateDescription _003CArrestingFromKnockout_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ArrestStateDescription _003CGettingUp_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ArrestStateDescription _003CArrested_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ArrestStateDescription _003CBribed_003Ek__BackingField;

		public static ReadOnlyEnum<ArrestStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ArrestStateDescription Handcuff
		{
			[CompilerGenerated]
			get
			{
				return _003CHandcuff_003Ek__BackingField;
			}
		}

		public static ArrestStateDescription Arresting
		{
			[CompilerGenerated]
			get
			{
				return _003CArresting_003Ek__BackingField;
			}
		}

		public static ArrestStateDescription ArrestingFromKnockout
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestingFromKnockout_003Ek__BackingField;
			}
		}

		public static ArrestStateDescription GettingUp
		{
			[CompilerGenerated]
			get
			{
				return _003CGettingUp_003Ek__BackingField;
			}
		}

		public static ArrestStateDescription Arrested
		{
			[CompilerGenerated]
			get
			{
				return _003CArrested_003Ek__BackingField;
			}
		}

		public static ArrestStateDescription Bribed
		{
			[CompilerGenerated]
			get
			{
				return _003CBribed_003Ek__BackingField;
			}
		}

		private ArrestStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
