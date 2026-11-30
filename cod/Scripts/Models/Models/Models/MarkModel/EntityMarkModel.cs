using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Marks;
using Models.References;

namespace Models.Models.MarkModel
{
	public class EntityMarkModel : IMarkModel
	{
		private readonly IPrimitiveData<int> _entityId;

		private readonly IPrimitiveData<long> _ts;

		[CompilerGenerated]
		private readonly MarkDescription _003CDescription_003Ek__BackingField;

		public MarkDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public EntityMarkModel(MarkDescription description, EntityMarkData data)
		{
		}

		public void Set(int entityId, long ts)
		{
		}

		public void Clear()
		{
		}
	}
}
