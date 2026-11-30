using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DetentionPoints
{
	[BinarySerializable]
	public class DetentionPointsActionTypeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CDetentionPoints_003Ek__BackingField;

		public int DetentionPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CDetentionPoints_003Ek__BackingField;
			}
		}

		public DetentionPointsActionTypeDescription(string id, int index, int detentionPoints)
			: base(null, 0)
		{
		}
	}
}
