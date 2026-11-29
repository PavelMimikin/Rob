using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings;

public class RenderersCullingPresetDescription : EnumItem
{
	private static readonly Enum<RenderersCullingPresetDescription> _enum;

	public static ReadOnlyEnum<RenderersCullingPresetDescription> Enum => null;

	public static RenderersCullingPresetDescription Low { get; }

	public static RenderersCullingPresetDescription Medium { get; }

	public static RenderersCullingPresetDescription High { get; }

	public static RenderersCullingPresetDescription Maximum { get; }

	public static RenderersCullingPresetDescription RenderAll { get; }

	private RenderersCullingPresetDescription(string id)
		: base(null, 0)
	{
	}
}
