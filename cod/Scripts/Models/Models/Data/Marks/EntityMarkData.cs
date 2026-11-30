using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Marks
{
	public class EntityMarkData : MarkData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CReference_003Ek__BackingField;

		public IPrimitiveData<int> Reference
		{
			[CompilerGenerated]
			get
			{
				return _003CReference_003Ek__BackingField;
			}
		}
	}
}
