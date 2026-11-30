using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Settlement
{
	[BinarySerializable]
	public class OwnedSettlementConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxCount_003Ek__BackingField;

		public int MaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCount_003Ek__BackingField;
			}
		}

		public OwnedSettlementConfig(int maxCount)
		{
		}
	}
}
