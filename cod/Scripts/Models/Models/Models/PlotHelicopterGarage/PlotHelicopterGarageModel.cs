using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Models.DescriptionModel;
using Models.Models.PlotHelicopter;
using Models.Models.PlotHelicopterGarageDestroy;
using Models.Models.PlotHelicopterGarageInitialize;
using Models.References;
using Models.References.Plot;

namespace Models.Models.PlotHelicopterGarage
{
	public class PlotHelicopterGarageModel
	{
		private readonly Dictionary<PlotHelicopterSlotDescription, PlotHelicopterModel> _helicopters;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationGarageDescription<PlotHelicopterSlotDescription>> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotHelicopterGarageInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotHelicopterGarageDestroyModel _003CDestroyModel_003Ek__BackingField;

		public DescriptionModel<LocationGarageDescription<PlotHelicopterSlotDescription>> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public PlotHelicopterGarageInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public PlotHelicopterGarageDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlotHelicopterSlotDescription, PlotHelicopterModel> Helicopters
		{
			get
			{
				return null;
			}
		}

		public PlotHelicopterGarageModel(ReferenceMapData<PlotHelicopterSlotDescription, PlotHelicopterData> helicoptersData)
		{
		}
	}
}
