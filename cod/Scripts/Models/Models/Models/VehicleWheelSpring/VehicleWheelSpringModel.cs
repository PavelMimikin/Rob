using Framework.Replication.Data.Primitive;
using Models.Models.Quantize;
using Models.Models.VehicleSuspensionSettings;

namespace Models.Models.VehicleWheelSpring
{
	public class VehicleWheelSpringModel
	{
		private readonly IPrimitiveData<int> _data;

		private readonly VehicleSuspensionSettingsModel _settings;

		private readonly QuantizeModel _quantizeModel;

		public float Value
		{
			get
			{
				return 0f;
			}
		}

		public VehicleWheelSpringModel(IPrimitiveData<int> data, VehicleSuspensionSettingsModel settings)
		{
		}

		public void Set(int quantizedValue)
		{
		}

		public void ConvertToDiscrete(float value, out float discreteValue, out int quantizedValue)
		{
			discreteValue = default(float);
			quantizedValue = default(int);
		}

		private float GetLength()
		{
			return 0f;
		}

		private float Normalize(float value)
		{
			return 0f;
		}

		private float Denormalize(float normalizedValue)
		{
			return 0f;
		}
	}
}
