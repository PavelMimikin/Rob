using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Character;
using Models.References.Inventory;
using Models.References.TimeEffect;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class UsableItemDescriptions
	{
		private static readonly Enum<UsableItemDescription> _enum;

		[CompilerGenerated]
		private static readonly UsableItemDescription _003CSyringeUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemDescription _003CSyringeEpic_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemDescription _003CArmorPlateUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemDescription _003CArmorPlateEpic_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemDescription _003CPainkillerUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemDescription _003CPainkillerEpic_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemDescription _003CAfakUncommon_003Ek__BackingField;

		public static ReadOnlyEnum<UsableItemDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static UsableItemDescription SyringeUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CSyringeUncommon_003Ek__BackingField;
			}
		}

		public static UsableItemDescription SyringeEpic
		{
			[CompilerGenerated]
			get
			{
				return _003CSyringeEpic_003Ek__BackingField;
			}
		}

		public static UsableItemDescription ArmorPlateUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorPlateUncommon_003Ek__BackingField;
			}
		}

		public static UsableItemDescription ArmorPlateEpic
		{
			[CompilerGenerated]
			get
			{
				return _003CArmorPlateEpic_003Ek__BackingField;
			}
		}

		public static UsableItemDescription PainkillerUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CPainkillerUncommon_003Ek__BackingField;
			}
		}

		public static UsableItemDescription PainkillerEpic
		{
			[CompilerGenerated]
			get
			{
				return _003CPainkillerEpic_003Ek__BackingField;
			}
		}

		public static UsableItemDescription AfakUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CAfakUncommon_003Ek__BackingField;
			}
		}

		private static UsableItemDescription New(string id, UsableItemTypeDescription type, long takeInTime, long castTime, long postCastTime, bool canUseInMove, bool canUseAutoRepeat, bool isNotFullHealthRequired, bool allowToChangeCrouchState, bool isInterruptByJumpInput, CharacterSpeed characterSpeed, BattleCharacterAnimatorLayerDescription characterAnimatorLayer, BattleCharacterAnimatorStateDescription castSpecialCharacterAnimatorState, BattleCharacterAnimatorStateDescription postCastSpecialCharacterAnimatorState, HealItemDescription healItem = null, TimeEffectDescription timeEffect = null, RestoreArmorDescription restoreArmor = null)
		{
			return null;
		}
	}
}
