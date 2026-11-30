using Framework.Replication.Data.Primitive;
using Models.References.Radio;

namespace Models.Models.RadioStation
{
	public class RadioStationModel
	{
		private readonly IPrimitiveData<RadioStationDescription> _data;

		public RadioStationDescription Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public RadioStationModel(IPrimitiveData<RadioStationDescription> data)
		{
		}
	}
}
