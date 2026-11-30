using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.SelectedVehicle;

namespace Models.Models.SelectedVehicles
{
	public class SelectedVehiclesModel<TVehicleSlotDescription, TVehicle>
	{
		private readonly Dictionary<TVehicleSlotDescription, SelectedVehicleModel<TVehicle>> _selectedVehicles;

		public SelectedVehicleModel<TVehicle> this[TVehicleSlotDescription slotDescription]
		{
			get
			{
				return null;
			}
		}

		public SelectedVehiclesModel(IReferenceMapData<TVehicleSlotDescription, IPrimitiveData<TVehicle>> data)
		{
		}

		public void Clear()
		{
		}
	}
}
