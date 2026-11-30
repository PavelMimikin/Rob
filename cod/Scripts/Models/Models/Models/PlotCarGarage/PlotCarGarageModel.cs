using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Models.DescriptionModel;
using Models.Models.PlotCarGarageDestroy;
using Models.Models.PlotCarGarageInitialize;
using Models.Models.PlotCarModel;
using Models.References;
using Models.References.Plot;

namespace Models.Models.PlotCarGarage
{
	public class PlotCarGarageModel
	{
		private readonly Dictionary<PlotCarSlotDescription, IPlotCarModel> _cars;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationGarageDescription<PlotCarSlotDescription>> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotCarGarageInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotCarGarageDestroyModel _003CDestroyModel_003Ek__BackingField;

		public DescriptionModel<LocationGarageDescription<PlotCarSlotDescription>> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public PlotCarGarageInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public PlotCarGarageDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlotCarSlotDescription, IPlotCarModel> Cars
		{
			get
			{
				return null;
			}
		}

		public PlotCarGarageModel(ReferenceMapData<PlotCarSlotDescription, PlotCarData> carsData)
		{
		}
	}
}
