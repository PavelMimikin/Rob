using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class BoltCutterDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsConsumable_003Ek__BackingField;

		public bool IsConsumable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsConsumable_003Ek__BackingField;
			}
		}

		public BoltCutterDescription(string id, int index, bool isConsumable)
			: base(null, 0)
		{
		}
	}
}
