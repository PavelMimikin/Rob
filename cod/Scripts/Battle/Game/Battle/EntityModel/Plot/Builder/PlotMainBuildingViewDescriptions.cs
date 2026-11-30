using Core;
using Game.Battle.Builder;
using Game.Battle.SettlementBuilder.CargoOpenWorkbench;
using Models.References.Builder;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class PlotMainBuildingViewDescriptions : ViewDescriptions<MainBuildingDescription, PlotMainBuildingViewDescription>
	{
		[field: SerializeField]
		public Vector3 CarBenchMarkerOffset { get; private set; }

		[field: SerializeField]
		public LocalizedString BuilderName { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription FirstAidCabinetsSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription StoragesSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription ShelvesSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription CollectionTableSlot { get; private set; }

		[field: SerializeField]
		public CargoWorkbenchTypeViewDescriptions CargoWorkbenchTypeViewDescriptions { get; private set; }

		private void OnValidate()
		{
		}
	}
}
