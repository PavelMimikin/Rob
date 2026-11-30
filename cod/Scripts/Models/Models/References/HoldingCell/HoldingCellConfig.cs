using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.HoldingCell
{
	[BinarySerializable]
	public class HoldingCellConfig
	{
		[CompilerGenerated]
		private readonly long _003CDetentionDuration_003Ek__BackingField;

		public long DetentionDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionDuration_003Ek__BackingField;
			}
		}

		public HoldingCellConfig(long detentionDuration)
		{
		}
	}
}
