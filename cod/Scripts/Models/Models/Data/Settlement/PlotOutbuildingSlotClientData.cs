using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CargoProductionWorkbench;

namespace Models.Data.Settlement
{
	public class PlotOutbuildingSlotClientData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoProductionWorkbenchRecipeDescription> _003CCargoProductionWorkbenchActiveRecipe_003Ek__BackingField;

		public IPrimitiveData<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchActiveRecipe
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchActiveRecipe_003Ek__BackingField;
			}
		}
	}
}
