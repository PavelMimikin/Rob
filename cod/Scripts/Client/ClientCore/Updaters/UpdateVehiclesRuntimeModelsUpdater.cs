using System.Collections.Generic;
using ClientCore.DataModel;
using ClientCore.DataModels;
using ClientCore.Time;
using ClientCore.UpdatedEntitiesModel;
using ClientCore.Utils;
using Framework.Core.Collections;
using Models.Models.Car;

namespace ClientCore.Updaters
{
	public class UpdateVehiclesRuntimeModelsUpdater : IClientUpdater
	{
		private readonly IDataModels _dataModels;

		private readonly IUpdatedEntitiesModel _updatedEntitiesModel;

		private readonly ReadOnly.Dictionary<int, CarModel> _cars;

		private readonly TimeModel _time;

		private readonly Dictionary<int, long> _entityIdToLastDataTickIndex;

		private long _lastServerUpdateTs;

		public UpdateVehiclesRuntimeModelsUpdater(IDataModels dataModels, IUpdatedEntitiesModel updatedEntitiesModel, ReadOnly.Dictionary<int, CarModel> cars, TimeModel time)
		{
		}

		public void Update()
		{
		}

		private bool NeedUpdateCar(CarModel car, IDataModel carDataModel, out long newDataTickIndex)
		{
			newDataTickIndex = default(long);
			return false;
		}

		private void UpdateCarDriveInput(CarModel car)
		{
		}
	}
}
