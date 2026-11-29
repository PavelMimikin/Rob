using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings;

public class ShaderWarmupCombinationDescription : EnumItem
{
	private static readonly Enum<ShaderWarmupCombinationDescription> _enum;

	public static ReadOnlyEnum<ShaderWarmupCombinationDescription> Enum => null;

	public bool Shadows { get; }

	public bool AdditionalShadows { get; }

	public bool HBAO { get; }

	public static ShaderWarmupCombinationDescription ShadowsAdditionalShadowsHBAO { get; }

	public static ShaderWarmupCombinationDescription ShadowsAdditionalShadows { get; }

	public static ShaderWarmupCombinationDescription ShadowsOnly { get; }

	public static ShaderWarmupCombinationDescription None { get; }

	public static ShaderWarmupCombinationDescription HBAOOnly { get; }

	public static ShaderWarmupCombinationDescription ShadowsHBAO { get; }

	private ShaderWarmupCombinationDescription(string id, bool shadows, bool additionalShadows, bool hbao)
		: base(null, 0)
	{
	}

	public static ShaderWarmupCombinationDescription From(bool shadows, bool additionalShadows, bool hbao)
	{
		return null;
	}

	public static ShaderWarmupCombinationDescription From(GameSettingsModel settings, AdvancedGameSettings advancedGameSettings)
	{
		return null;
	}

	public bool Includes(ShaderWarmupCombinationDescription combination)
	{
		return false;
	}
}
