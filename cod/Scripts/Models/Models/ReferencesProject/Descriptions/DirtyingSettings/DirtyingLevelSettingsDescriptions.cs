using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.DirtyingSettings;

namespace Models.ReferencesProject.Descriptions.DirtyingSettings
{
	public static class DirtyingLevelSettingsDescriptions
	{
		private static readonly Enum<DirtyingLevelSettings> _enum;

		[CompilerGenerated]
		private static readonly DirtyingLevelSettings _003CDefault_003Ek__BackingField;

		public static readonly DirtyingLevelSettings City;

		public static readonly DirtyingLevelSettings Desert;

		public static ReadOnlyEnum<DirtyingLevelSettings> Enum
		{
			get
			{
				return null;
			}
		}

		public static DirtyingLevelSettings Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static DirtyingLevelSettings New(string id, Dictionary<byte, DirtySurfaceModifiers> vehicleDirtyingModifiers, Dictionary<byte, DirtySurfaceModifiers> characterDirtyingModifiers)
		{
			return null;
		}
	}
}
