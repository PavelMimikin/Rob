using Framework.Core.BinaryStream;

namespace Models.References.DirtyingSettings
{
	public static class DirtyingLevelSettingsBinarySerializer
	{
		public static void WriteDirtyingLevelSettings(this IBinaryWriteStream stream0, DirtyingLevelSettings value)
		{
		}

		public static bool TryReadDirtyingLevelSettings(this IBinaryReadStream stream0, out DirtyingLevelSettings value0)
		{
			value0 = null;
			return false;
		}
	}
}
