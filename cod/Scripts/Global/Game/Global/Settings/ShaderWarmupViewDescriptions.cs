using Content.ContentWrappers;
using Core;

namespace Game.Global.Settings
{
	public class ShaderWarmupViewDescriptions : ViewDescriptions<ShaderWarmupCombinationDescription, ShaderWarmupViewDescription>
	{
		public bool TryGetCollection(ShaderWarmupCombinationDescription combination, out ShaderVariantCollectionContent collection)
		{
			collection = null;
			return false;
		}
	}
}
