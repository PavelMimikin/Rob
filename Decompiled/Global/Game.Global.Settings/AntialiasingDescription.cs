using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using UnityEngine.Rendering.Universal;

namespace Game.Global.Settings;

public class AntialiasingDescription : EnumItem
{
	private static readonly Enum<AntialiasingDescription> _enum;

	public static ReadOnlyEnum<AntialiasingDescription> Enum => null;

	public AntialiasingMode AntialiasingMode { get; }

	public MsaaQuality MsaaQuality { get; }

	public bool HasDisplayName { get; }

	public string DisplayName { get; }

	public static AntialiasingDescription Disabled { get; }

	public static AntialiasingDescription Smaa { get; }

	public static AntialiasingDescription X4 { get; }

	public static AntialiasingDescription SmaaX4 { get; }

	public static AntialiasingDescription Taa { get; }

	private AntialiasingDescription(string id, AntialiasingMode antialiasingMode, MsaaQuality msaaQuality, bool hasDisplayName)
		: base(null, 0)
	{
	}

	private static string BuildName(AntialiasingMode antialiasingMode, MsaaQuality msaaQuality)
	{
		return null;
	}

	private static string GetAntialiasingModeName(AntialiasingMode antialiasingMode)
	{
		return null;
	}

	private static string GetMsaaQualityName(MsaaQuality msaaQuality)
	{
		return null;
	}
}
