using Core;
using Kefir.InspectorAttributes;
using Models.References.Access;
using UnityEngine;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityViewDescriptions : ViewDescriptions<AccessEntityDescription, AccessEntityViewDescription>
	{
		[field: SerializeField]
		[field: TooltipIcon("Сколько мс HUD-маркер здания постепенно гаснет после того, как здание пропало из HighlightedBuildingsModel (лут украден)", null)]
		public long TheftMarkerFadeDuration { get; private set; }
	}
}
