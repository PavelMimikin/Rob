using System.Runtime.CompilerServices;
using Models.Models.ContainerEntityInventory;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerInventoryEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly ContainerEntityInventoryModel _003CServerModel_003Ek__BackingField;

		public ContainerEntityInventoryModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public ContainerInventoryEntityModel(int id, ContainerEntityInventoryModel serverModel)
			: base(0)
		{
		}
	}
}
