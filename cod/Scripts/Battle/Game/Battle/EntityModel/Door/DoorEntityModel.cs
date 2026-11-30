using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel.Door
{
	public class DoorEntityModel<T> : EntityModel
	{
		[CompilerGenerated]
		private readonly T _003CServerModel_003Ek__BackingField;

		public T ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public DoorEntityModel(int id, T serverModel)
			: base(0)
		{
		}
	}
}
