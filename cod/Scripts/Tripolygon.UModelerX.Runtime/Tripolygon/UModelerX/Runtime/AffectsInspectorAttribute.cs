using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	public sealed class AffectsInspectorAttribute : ScopeAffectionAttribute
	{
		public const string Inspector = "Inspector";

		public AffectsInspectorAttribute()
			: base(null)
		{
		}
	}
}
