using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.SettingsOverride.Cars;
using Models.Data.SettingsOverride.Helicopters;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Data.SettingsOverride
{
	public class WorldSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<CarDescription, CarSettingsOverrideData> _003CCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<HelicopterDescription, HelicopterSettingsOverrideData> _003CHelicopters_003Ek__BackingField;

		public ReferenceMapData<CarDescription, CarSettingsOverrideData> Cars
		{
			[CompilerGenerated]
			get
			{
				return _003CCars_003Ek__BackingField;
			}
		}

		public ReferenceMapData<HelicopterDescription, HelicopterSettingsOverrideData> Helicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopters_003Ek__BackingField;
			}
		}
	}
}
