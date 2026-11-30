using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Cargo;

namespace Models.Models.LocationEventDataModel
{
	public class RobberLocationEventModels : IRobberLocationEventModels
	{
		[CompilerGenerated]
		private readonly IPrimitiveModel<LocationEventDescription> _003CEventModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CStartTsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<LocationEventCargoSpawnPointDescription> _003CCargoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CContainerEntity_003Ek__BackingField;

		public IPrimitiveModel<LocationEventDescription> EventModel
		{
			[CompilerGenerated]
			get
			{
				return _003CEventModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> StartTsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<LocationEventCargoSpawnPointDescription> CargoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> ContainerEntity
		{
			[CompilerGenerated]
			get
			{
				return _003CContainerEntity_003Ek__BackingField;
			}
		}

		public RobberLocationEventModels(LocationEventData data)
		{
		}

		public bool IsActiveEventContainer(int entityId, long nowTs)
		{
			return false;
		}
	}
}
