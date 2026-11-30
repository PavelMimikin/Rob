using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Models
{
	public sealed class AffectsHotspotEditorAttribute : ScopeAffectionAttribute
	{
		public const string HotspotEditor = "HotspotEditor";

		public AffectsHotspotEditorAttribute()
			: base(null)
		{
		}
	}
}
