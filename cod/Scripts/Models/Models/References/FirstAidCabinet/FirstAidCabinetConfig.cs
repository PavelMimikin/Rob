using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.FirstAidCabinet
{
	[BinarySerializable]
	public class FirstAidCabinetConfig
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

		public FirstAidCabinetConfig(long interactTime)
		{
		}
	}
}
