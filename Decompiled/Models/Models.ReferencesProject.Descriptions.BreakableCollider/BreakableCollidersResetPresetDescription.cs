using Models.References.BreakableCollider;

namespace Models.ReferencesProject.Descriptions.BreakableCollider;

public class BreakableCollidersResetPresetDescription
{
	public BreakableCollidersResetConfig City { get; }

	public BreakableCollidersResetConfig Desert { get; }

	public BreakableCollidersResetConfig Prison { get; }

	public static BreakableCollidersResetPresetDescription Default { get; }

	public static BreakableCollidersResetPresetDescription Performance { get; }

	private BreakableCollidersResetPresetDescription(BreakableCollidersResetConfig city, BreakableCollidersResetConfig desert, BreakableCollidersResetConfig prison)
	{
	}
}
