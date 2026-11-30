using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class CumulativeCargoDescriptions
	{
		private static readonly Enum<CumulativeCargoDescription> _enum;

		[CompilerGenerated]
		private static readonly CumulativeCargoDescription _003CBushGrowing1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeCargoDescription _003CBushGrowing2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeCargoDescription _003CBushGrowing3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeCargoDescription _003CSoftCrystal1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeCargoDescription _003CSoftCrystal2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CumulativeCargoDescription _003CSoftCrystal3_003Ek__BackingField;

		public static ReadOnlyEnum<CumulativeCargoDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CumulativeCargoDescription BushGrowing1
		{
			[CompilerGenerated]
			get
			{
				return _003CBushGrowing1_003Ek__BackingField;
			}
		}

		public static CumulativeCargoDescription BushGrowing2
		{
			[CompilerGenerated]
			get
			{
				return _003CBushGrowing2_003Ek__BackingField;
			}
		}

		public static CumulativeCargoDescription BushGrowing3
		{
			[CompilerGenerated]
			get
			{
				return _003CBushGrowing3_003Ek__BackingField;
			}
		}

		public static CumulativeCargoDescription SoftCrystal1
		{
			[CompilerGenerated]
			get
			{
				return _003CSoftCrystal1_003Ek__BackingField;
			}
		}

		public static CumulativeCargoDescription SoftCrystal2
		{
			[CompilerGenerated]
			get
			{
				return _003CSoftCrystal2_003Ek__BackingField;
			}
		}

		public static CumulativeCargoDescription SoftCrystal3
		{
			[CompilerGenerated]
			get
			{
				return _003CSoftCrystal3_003Ek__BackingField;
			}
		}

		private static CumulativeCargoDescription New(string id, int maxPointsAmount, Func<CargoDescription> cargoForConversion)
		{
			return null;
		}
	}
}
