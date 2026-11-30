using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	public sealed class AffectsSceneViewAttribute : ScopeAffectionAttribute
	{
		public const string SceneView = "SceneView";

		public AffectsSceneViewAttribute()
			: base(null)
		{
		}
	}
}
