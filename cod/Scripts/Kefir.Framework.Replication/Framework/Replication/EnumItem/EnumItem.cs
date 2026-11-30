using System.Runtime.CompilerServices;
using Framework.Core.Identified;

namespace Framework.Replication.EnumItem
{
	public abstract class EnumItem : Identified, IEnumItem, IIdentified
	{
		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		protected EnumItem(string id, int index)
			: base(null)
		{
		}
	}
}
