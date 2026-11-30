using System.Collections.Generic;
using Models.Data.SettingsOverride;
using Models.Models.CarSettingsOverride;
using Models.Models.HelicopterSettingsOverride;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Models.WorldSettingsOverride
{
	public class WorldSettingsOverrideModel
	{
		private readonly Dictionary<CarDescription, CarSettingsOverrideModel> _cars;

		private readonly Dictionary<HelicopterDescription, HelicopterSettingsOverrideModel> _helicopters;

		public WorldSettingsOverrideModel(WorldSettingsOverrideData data)
		{
		}

		public CarSettingsOverrideModel GetCar(CarDescription description)
		{
			return null;
		}

		public HelicopterSettingsOverrideModel GetHelicopter(HelicopterDescription description)
		{
			return null;
		}
	}
}
