using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Models
{
	public sealed class AffectsPainting2DAttribute : ScopeAffectionAttribute
	{
		public const string Painting2D = "Painting2D";

		public AffectsPainting2DAttribute()
			: base(null)
		{
		}
	}
}
