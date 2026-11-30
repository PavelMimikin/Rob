using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.References.Inventory
{
	public class EquipDescription
	{
		public static readonly List<EquipDescription> Items;

		[CompilerGenerated]
		private readonly Func<WeaponPreset> _003CPrimaryWeaponFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponPreset> _003CSecondaryWeaponFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipPresetDescription _003CEquipPreset_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CDevelopStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CDevelopRespawn_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CPlaytestStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CPlaytestRespawn_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CProductionStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CProductionRespawn_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CPerformanceStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipDescription _003CPerformanceRespawn_003Ek__BackingField;

		public Func<WeaponPreset> PrimaryWeaponFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPrimaryWeaponFunc_003Ek__BackingField;
			}
		}

		public WeaponPreset PrimaryWeapon
		{
			get
			{
				return null;
			}
		}

		public Func<WeaponPreset> SecondaryWeaponFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecondaryWeaponFunc_003Ek__BackingField;
			}
		}

		public WeaponPreset SecondaryWeapon
		{
			get
			{
				return null;
			}
		}

		public EquipPresetDescription EquipPreset
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipPreset_003Ek__BackingField;
			}
		}

		public static EquipDescription DevelopStart
		{
			[CompilerGenerated]
			get
			{
				return _003CDevelopStart_003Ek__BackingField;
			}
		}

		public static EquipDescription DevelopRespawn
		{
			[CompilerGenerated]
			get
			{
				return _003CDevelopRespawn_003Ek__BackingField;
			}
		}

		public static EquipDescription PlaytestStart
		{
			[CompilerGenerated]
			get
			{
				return _003CPlaytestStart_003Ek__BackingField;
			}
		}

		public static EquipDescription PlaytestRespawn
		{
			[CompilerGenerated]
			get
			{
				return _003CPlaytestRespawn_003Ek__BackingField;
			}
		}

		public static EquipDescription ProductionStart
		{
			[CompilerGenerated]
			get
			{
				return _003CProductionStart_003Ek__BackingField;
			}
		}

		public static EquipDescription ProductionRespawn
		{
			[CompilerGenerated]
			get
			{
				return _003CProductionRespawn_003Ek__BackingField;
			}
		}

		public static EquipDescription PerformanceStart
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceStart_003Ek__BackingField;
			}
		}

		public static EquipDescription PerformanceRespawn
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceRespawn_003Ek__BackingField;
			}
		}

		private EquipDescription(Func<WeaponPreset> primaryWeaponFunc, Func<WeaponPreset> secondaryWeaponFunc, EquipPresetDescription equipPreset)
		{
		}
	}
}
