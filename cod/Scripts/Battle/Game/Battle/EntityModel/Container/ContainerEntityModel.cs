using System.Runtime.CompilerServices;
using Models.Models.Container;
using Models.References.Building;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly ContainerModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientContainerModel _003CClientModel_003Ek__BackingField;

		public ContainerModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public ClientContainerModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public ContainerEntityModel(int id, ContainerModel serverModel, LocationBuildingDescription building)
			: base(0)
		{
		}
	}
}
