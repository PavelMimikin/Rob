using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class ReliableNotificationDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsRealmScoped_003Ek__BackingField;

		public bool IsRealmScoped
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRealmScoped_003Ek__BackingField;
			}
		}

		public ReliableNotificationDescription(string id, int index, bool isRealmScoped)
			: base(null, 0)
		{
		}
	}
}
