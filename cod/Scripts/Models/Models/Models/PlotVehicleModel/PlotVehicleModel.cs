using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.Data;
using Models.Models.BreachStateEntity;
using Models.Models.DescriptionModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.PlotVehicleModelAdapter;
using Models.Models.PlotVehicleSlotCollidersModel;
using Models.Models.PlotVehicleTransformModel;
using Models.Models.PrimitiveModel;
using Models.References.Plot;

namespace Models.Models.PlotVehicleModel
{
	public abstract class PlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> : IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription>, IPlotVehicleModel where TVehicleDescription : class, IEnumItem
	{
		private readonly PlotVehicleData<TVehicleDescription> _data;

		private readonly IPlotVehicleModelAdapter<TVehicleDescription> _plotVehicleModelAdapter;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPlotVehicleTransformModel _003CTransformModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPlotVehicleSlotCollidersModel _003CCollidersModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003CTrunkOpenedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsTrunkEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasFreeCargoSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CTrunkBreachModel_003Ek__BackingField;

		public DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public LocationVehicleSlotDescription<TPlotVehicleSlotDescription> Description
		{
			get
			{
				return null;
			}
		}

		public bool HasVehicle
		{
			get
			{
				return false;
			}
		}

		public bool HasTrunk
		{
			get
			{
				return false;
			}
		}

		public bool IsVehicleSpawned
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool HasColliders
		{
			get
			{
				return false;
			}
		}

		public TVehicleDescription VehicleDescription
		{
			get
			{
				return null;
			}
		}

		public IPlotVehicleTransformModel TransformModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTransformModel_003Ek__BackingField;
			}
		}

		public IPlotVehicleSlotCollidersModel CollidersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCollidersModel_003Ek__BackingField;
			}
		}

		public InteractableObjectOpenedModel TrunkOpenedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkOpenedModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsTrunkEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTrunkEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasFreeCargoSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CHasFreeCargoSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public BreachStateEntityModel TrunkBreachModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkBreachModel_003Ek__BackingField;
			}
		}

		protected PlotVehicleModel(PlotVehicleData<TVehicleDescription> data, IPlotVehicleModelAdapter<TVehicleDescription> plotVehicleModelAdapter)
		{
		}

		public void SetVehicle(TVehicleDescription vehicleDescription)
		{
		}

		public void Clear()
		{
		}
	}
}
