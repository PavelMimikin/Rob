using Framework.Replication.EnumItem;

namespace Models.Utils.EnumItem
{
	public abstract class MyEnumItem : Framework.Replication.EnumItem.EnumItem
	{
		protected MyEnumItem(string id, int index)
			: base(null, 0)
		{
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		private bool Equals(MyEnumItem other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(MyEnumItem item1, MyEnumItem item2)
		{
			return false;
		}

		public static bool operator !=(MyEnumItem item1, MyEnumItem item2)
		{
			return false;
		}
	}
}
