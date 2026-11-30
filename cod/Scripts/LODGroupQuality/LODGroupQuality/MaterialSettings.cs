using System.Runtime.CompilerServices;
using UnityEngine;

namespace LODGroupQuality
{
	public static class MaterialSettings
	{
		public abstract class MaterialStrategyHolder : MaterialStrategy
		{
			public abstract MaterialStrategy Strategy { get; }

			public override Material CreateInstance(Material material)
			{
				return null;
			}

			public override void DestroyInstance(Material material)
			{
			}
		}

		public abstract class CharacterMaterialTuner
		{
			public abstract MaterialStrategyHolder Beard { get; }

			public abstract MaterialStrategyHolder Body { get; }

			public abstract MaterialStrategyHolder Hair { get; }

			public abstract MaterialStrategyHolder Head { get; }

			public abstract MaterialStrategyHolder Bag { get; }

			public abstract MaterialStrategyHolder Mask { get; }

			public abstract MaterialStrategyHolder Keychain { get; }
		}

		private class InstanceHolder : MaterialStrategyHolder
		{
			public override MaterialStrategy Strategy
			{
				get
				{
					return null;
				}
			}
		}

		private class InstanceTuner : CharacterMaterialTuner
		{
			[CompilerGenerated]
			private readonly MaterialStrategyHolder _003CBeard_003Ek__BackingField;

			[CompilerGenerated]
			private readonly MaterialStrategyHolder _003CBody_003Ek__BackingField;

			[CompilerGenerated]
			private readonly MaterialStrategyHolder _003CHair_003Ek__BackingField;

			[CompilerGenerated]
			private readonly MaterialStrategyHolder _003CHead_003Ek__BackingField;

			[CompilerGenerated]
			private readonly MaterialStrategyHolder _003CBag_003Ek__BackingField;

			[CompilerGenerated]
			private readonly MaterialStrategyHolder _003CMask_003Ek__BackingField;

			[CompilerGenerated]
			private readonly MaterialStrategyHolder _003CKeychain_003Ek__BackingField;

			public override MaterialStrategyHolder Beard
			{
				[CompilerGenerated]
				get
				{
					return _003CBeard_003Ek__BackingField;
				}
			}

			public override MaterialStrategyHolder Body
			{
				[CompilerGenerated]
				get
				{
					return _003CBody_003Ek__BackingField;
				}
			}

			public override MaterialStrategyHolder Hair
			{
				[CompilerGenerated]
				get
				{
					return _003CHair_003Ek__BackingField;
				}
			}

			public override MaterialStrategyHolder Head
			{
				[CompilerGenerated]
				get
				{
					return _003CHead_003Ek__BackingField;
				}
			}

			public override MaterialStrategyHolder Bag
			{
				[CompilerGenerated]
				get
				{
					return _003CBag_003Ek__BackingField;
				}
			}

			public override MaterialStrategyHolder Mask
			{
				[CompilerGenerated]
				get
				{
					return _003CMask_003Ek__BackingField;
				}
			}

			public override MaterialStrategyHolder Keychain
			{
				[CompilerGenerated]
				get
				{
					return _003CKeychain_003Ek__BackingField;
				}
			}
		}

		private static readonly MaterialStrategy _instance;

		[CompilerGenerated]
		private static readonly CharacterMaterialTuner _003CManMaterialTuner_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CharacterMaterialTuner _003CWomanMaterialTuner_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MaterialStrategyHolder _003CVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MaterialStrategyHolder _003CWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MaterialStrategyHolder _003CEnvironment_003Ek__BackingField;

		public static CharacterMaterialTuner ManMaterialTuner
		{
			[CompilerGenerated]
			get
			{
				return _003CManMaterialTuner_003Ek__BackingField;
			}
		}

		public static CharacterMaterialTuner WomanMaterialTuner
		{
			[CompilerGenerated]
			get
			{
				return _003CWomanMaterialTuner_003Ek__BackingField;
			}
		}

		public static MaterialStrategyHolder Vehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicle_003Ek__BackingField;
			}
		}

		public static MaterialStrategyHolder Weapon
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon_003Ek__BackingField;
			}
		}

		public static MaterialStrategyHolder Environment
		{
			[CompilerGenerated]
			get
			{
				return _003CEnvironment_003Ek__BackingField;
			}
		}
	}
}
