using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.CumulativeObjects
{
	[BinarySerializable]
	public class CumulativeChargerConfig
	{
		[CompilerGenerated]
		private readonly long _003CInteractTime_003Ek__BackingField;

		public long InteractTime
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractTime_003Ek__BackingField;
			}
		}

		public CumulativeChargerConfig(long interactTime)
		{
		}
	}
}
