using System.Collections.Generic;
using Core;
using Game.Battle.Builder;
using Game.Battle.SettlementBuilder;
using Game.Battle.SettlementBuilder.CargoOpenWorkbench;
using Models.References.Builder;
using Models.References.CargoProductionWorkbench;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class PlotOutbuildingViewDescriptions : ViewDescriptions<OutbuildingDescription, PlotOutbuildingViewDescription>
	{
		[SerializeField]
		private List<MethLaboratoryViewDescription> _smokeVfxList;

		private readonly Dictionary<string, MethLaboratoryViewDescription> _smokeVfxDict;

		[field: SerializeField]
		public LocalizedString BuilderName { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription FirstAidCabinetsSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription CargoProductionWorkbenchesSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription StoragesSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription ShelvesSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription CollectionTableSlot { get; private set; }

		[field: SerializeField]
		public CargoChargeWorkbenchTypeViewDescriptions CargoChargeWorkbenchTypeViewDescriptions { get; private set; }

		[field: SerializeField]
		public CargoWorkbenchTypeViewDescriptions CargoWorkbenchTypeViewDescriptions { get; private set; }

		public MethLaboratoryViewDescription GetMethLabViewDescription(CargoProductionWorkbenchRecipeDescription description)
		{
			return null;
		}

		protected override void AfterDeserialize()
		{
		}

		private void OnValidate()
		{
		}
	}
}
