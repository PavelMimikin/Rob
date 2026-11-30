using System.Runtime.CompilerServices;
using Models.Models.Roulette;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Roulette
{
	[BinarySerializable]
	public class RouletteBetDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly RouletteBetType _003CType_003Ek__BackingField;

		public RouletteBetType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public RouletteBetDescription(string id, int index, RouletteBetType type)
			: base(null, 0)
		{
		}
	}
}
