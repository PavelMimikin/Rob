using UnityEngine;

namespace LODGroupQuality;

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
		public override MaterialStrategy Strategy => null;
	}

	private class InstanceTuner : CharacterMaterialTuner
	{
		public override MaterialStrategyHolder Beard { get; }

		public override MaterialStrategyHolder Body { get; }

		public override MaterialStrategyHolder Hair { get; }

		public override MaterialStrategyHolder Head { get; }

		public override MaterialStrategyHolder Bag { get; }

		public override MaterialStrategyHolder Mask { get; }

		public override MaterialStrategyHolder Keychain { get; }
	}

	private static readonly MaterialStrategy _instance;

	public static CharacterMaterialTuner ManMaterialTuner { get; }

	public static CharacterMaterialTuner WomanMaterialTuner { get; }

	public static MaterialStrategyHolder Vehicle { get; }

	public static MaterialStrategyHolder Weapon { get; }

	public static MaterialStrategyHolder Environment { get; }
}
