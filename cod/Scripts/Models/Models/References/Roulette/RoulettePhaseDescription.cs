using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Roulette
{
	[BinarySerializable]
	public class RoulettePhaseDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CDuration_003Ek__BackingField;

		public long Duration
		{
			[CompilerGenerated]
			get
			{
				return _003CDuration_003Ek__BackingField;
			}
		}

		public RoulettePhaseDescription(string id, int index, long duration)
			: base(null, 0)
		{
		}
	}
}
