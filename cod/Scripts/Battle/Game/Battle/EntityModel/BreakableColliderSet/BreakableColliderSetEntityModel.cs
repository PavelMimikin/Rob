using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.BreakableColliderSet;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderSetEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly BreakableColliderSetModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CVehicleCollisionsIndexes_003Ek__BackingField;

		public BreakableColliderSetModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public HashSet<int> VehicleCollisionsIndexes
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleCollisionsIndexes_003Ek__BackingField;
			}
		}

		public BreakableColliderSetEntityModel(int id, BreakableColliderSetModel serverModel)
			: base(0)
		{
		}
	}
}
