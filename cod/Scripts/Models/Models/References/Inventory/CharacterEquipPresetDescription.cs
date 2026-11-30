using System.Runtime.CompilerServices;

namespace Models.References.Inventory
{
	public class CharacterEquipPresetDescription
	{
		[CompilerGenerated]
		private readonly EquipDescription _003CStartEquip_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipDescription _003CRespawnEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterEquipPresetDescription _003CDevelop_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterEquipPresetDescription _003CPlaytest_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterEquipPresetDescription _003CProduction_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterEquipPresetDescription _003CPerformance_003Ek__BackingField;

		public EquipDescription StartEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CStartEquip_003Ek__BackingField;
			}
		}

		public EquipDescription RespawnEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnEquip_003Ek__BackingField;
			}
		}

		public static CharacterEquipPresetDescription Develop
		{
			[CompilerGenerated]
			get
			{
				return _003CDevelop_003Ek__BackingField;
			}
		}

		public static CharacterEquipPresetDescription Playtest
		{
			[CompilerGenerated]
			get
			{
				return _003CPlaytest_003Ek__BackingField;
			}
		}

		public static CharacterEquipPresetDescription Production
		{
			[CompilerGenerated]
			get
			{
				return _003CProduction_003Ek__BackingField;
			}
		}

		public static CharacterEquipPresetDescription Performance
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformance_003Ek__BackingField;
			}
		}

		private CharacterEquipPresetDescription(EquipDescription startEquip, EquipDescription respawnEquip)
		{
		}
	}
}
