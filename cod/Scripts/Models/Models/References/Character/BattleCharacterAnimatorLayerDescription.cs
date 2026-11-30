using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character
{
	public class BattleCharacterAnimatorLayerDescription : EnumItem
	{
		private static readonly Enum<BattleCharacterAnimatorLayerDescription> _enum;

		private readonly Func<BattleCharacterAnimatorLayerDescription> _parentLayerFunc;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CUnarmed_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CRifle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CPistol_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CUsableItem_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CKnockout_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CCargoBox_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CCargoBags_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CCargoBushes_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CBoxingUnarmed_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorLayerDescription _003CActionUpperBody_003Ek__BackingField;

		public static ReadOnlyEnum<BattleCharacterAnimatorLayerDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattleCharacterAnimatorLayerDescription Default
		{
			get
			{
				return null;
			}
		}

		public static BattleCharacterAnimatorLayerDescription Unarmed
		{
			[CompilerGenerated]
			get
			{
				return _003CUnarmed_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription Rifle
		{
			[CompilerGenerated]
			get
			{
				return _003CRifle_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription Pistol
		{
			[CompilerGenerated]
			get
			{
				return _003CPistol_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription UsableItem
		{
			[CompilerGenerated]
			get
			{
				return _003CUsableItem_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription Knockout
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockout_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription CargoBox
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoBox_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription CargoBags
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoBags_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription CargoBushes
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoBushes_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription BoxingUnarmed
		{
			[CompilerGenerated]
			get
			{
				return _003CBoxingUnarmed_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorLayerDescription ActionUpperBody
		{
			[CompilerGenerated]
			get
			{
				return _003CActionUpperBody_003Ek__BackingField;
			}
		}

		private BattleCharacterAnimatorLayerDescription(string id, Func<BattleCharacterAnimatorLayerDescription> parentLayerFunc)
			: base(null, 0)
		{
		}

		public BattleCharacterAnimatorLayerDescription GetParentLayer()
		{
			return null;
		}
	}
}
