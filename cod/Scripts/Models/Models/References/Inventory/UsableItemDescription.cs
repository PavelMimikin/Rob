using System;
using System.Runtime.CompilerServices;
using Models.References.Character;
using Models.References.TimeEffect;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class UsableItemDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<UsableItemTypeDescription> _003CTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeInTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPostCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanUseInMove_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanUseAutoRepeat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CAllowToChangeCrouchState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsInterruptByJumpInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSpeed _003CCharacterSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleCharacterAnimatorLayerDescription> _003CCharacterAnimatorLayerFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleCharacterAnimatorStateDescription> _003CCastSpecialCharacterAnimatorStateFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BattleCharacterAnimatorStateDescription> _003CPostCastSpecialCharacterAnimatorStateFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HealItemDescription> _003CHealItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TimeEffectDescription> _003CTimeEffectFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RestoreArmorDescription> _003CRestoreArmorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsNotFullHealthRequired_003Ek__BackingField;

		public Func<UsableItemTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public UsableItemTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public long TakeInTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeInTime_003Ek__BackingField;
			}
		}

		public long CastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCastTime_003Ek__BackingField;
			}
		}

		public long PostCastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPostCastTime_003Ek__BackingField;
			}
		}

		public bool CanUseInMove
		{
			[CompilerGenerated]
			get
			{
				return _003CCanUseInMove_003Ek__BackingField;
			}
		}

		public bool CanUseAutoRepeat
		{
			[CompilerGenerated]
			get
			{
				return _003CCanUseAutoRepeat_003Ek__BackingField;
			}
		}

		public bool AllowToChangeCrouchState
		{
			[CompilerGenerated]
			get
			{
				return _003CAllowToChangeCrouchState_003Ek__BackingField;
			}
		}

		public bool IsInterruptByJumpInput
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInterruptByJumpInput_003Ek__BackingField;
			}
		}

		public CharacterSpeed CharacterSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterSpeed_003Ek__BackingField;
			}
		}

		public Func<BattleCharacterAnimatorLayerDescription> CharacterAnimatorLayerFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterAnimatorLayerFunc_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorLayerDescription CharacterAnimatorLayer
		{
			get
			{
				return null;
			}
		}

		public Func<BattleCharacterAnimatorStateDescription> CastSpecialCharacterAnimatorStateFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCastSpecialCharacterAnimatorStateFunc_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorStateDescription CastSpecialCharacterAnimatorState
		{
			get
			{
				return null;
			}
		}

		public Func<BattleCharacterAnimatorStateDescription> PostCastSpecialCharacterAnimatorStateFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPostCastSpecialCharacterAnimatorStateFunc_003Ek__BackingField;
			}
		}

		public BattleCharacterAnimatorStateDescription PostCastSpecialCharacterAnimatorState
		{
			get
			{
				return null;
			}
		}

		public Func<HealItemDescription> HealItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHealItemFunc_003Ek__BackingField;
			}
		}

		public HealItemDescription HealItem
		{
			get
			{
				return null;
			}
		}

		public Func<TimeEffectDescription> TimeEffectFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeEffectFunc_003Ek__BackingField;
			}
		}

		public TimeEffectDescription TimeEffect
		{
			get
			{
				return null;
			}
		}

		public Func<RestoreArmorDescription> RestoreArmorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRestoreArmorFunc_003Ek__BackingField;
			}
		}

		public RestoreArmorDescription RestoreArmor
		{
			get
			{
				return null;
			}
		}

		public bool IsRestoreArmor
		{
			get
			{
				return false;
			}
		}

		public bool IsHealItem
		{
			get
			{
				return false;
			}
		}

		public bool IsTimeEffectItem
		{
			get
			{
				return false;
			}
		}

		public bool IsNotFullHealthRequired
		{
			[CompilerGenerated]
			get
			{
				return _003CIsNotFullHealthRequired_003Ek__BackingField;
			}
		}

		public UsableItemDescription(string id, int index, Func<UsableItemTypeDescription> typeFunc, long takeInTime, long castTime, long postCastTime, bool canUseInMove, bool canUseAutoRepeat, bool isNotFullHealthRequired, bool allowToChangeCrouchState, bool isInterruptByJumpInput, CharacterSpeed characterSpeed, Func<BattleCharacterAnimatorLayerDescription> characterAnimatorLayerFunc, Func<BattleCharacterAnimatorStateDescription> castSpecialCharacterAnimatorStateFunc, Func<BattleCharacterAnimatorStateDescription> postCastSpecialCharacterAnimatorStateFunc, Func<HealItemDescription> healItemFunc = null, Func<TimeEffectDescription> timeEffectFunc = null, Func<RestoreArmorDescription> restoreArmorFunc = null)
			: base(null, 0)
		{
		}
	}
}
