using Core;
using Models.References.Plot;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot
{
	public class PlotSchemeViewDescriptions : ViewDescriptions<PlotSchemeDescription, PlotSchemeViewDescription>
	{
		[field: SerializeField]
		public Vector3 BuilderConstructionSlotsPositionOffset { get; private set; }

		private void OnValidate()
		{
		}
	}
}
