using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Backends
{
	internal sealed class BackendsInjectModule : InjectModule
	{
		public override void Load()
		{
		}

		private static IHostResolver CreateHostResolver()
		{
			return null;
		}
	}
}
