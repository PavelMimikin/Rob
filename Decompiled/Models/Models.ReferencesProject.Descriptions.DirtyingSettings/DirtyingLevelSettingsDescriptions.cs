using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.DirtyingSettings;

namespace Models.ReferencesProject.Descriptions.DirtyingSettings;

public static class DirtyingLevelSettingsDescriptions
{
	private static readonly Enum<DirtyingLevelSettings> _enum;

	public static readonly DirtyingLevelSettings City;

	public static readonly DirtyingLevelSettings Desert;

	public static ReadOnlyEnum<DirtyingLevelSettings> Enum => null;

	public static DirtyingLevelSettings Default { get; }

	private static DirtyingLevelSettings New(string id, Dictionary<byte, DirtySurfaceModifiers> vehicleDirtyingModifiers, Dictionary<byte, DirtySurfaceModifiers> characterDirtyingModifiers)
	{
		return null;
	}
}
