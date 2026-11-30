using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanLogsConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxDataLength_003Ek__BackingField;

		public int MaxDataLength
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDataLength_003Ek__BackingField;
			}
		}

		public ClanLogsConfig(int maxDataLength)
		{
		}
	}
}
