using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Models
{
	public sealed class AffectsUVEditorAttribute : ScopeAffectionAttribute
	{
		public const string UVEditor = "UVEditor";

		public AffectsUVEditorAttribute()
			: base(null)
		{
		}
	}
}
