using System.Runtime.CompilerServices;

namespace Content.ContentWrappers
{
	public class LoadedContentScope : ILoadedContentScope
	{
		[CompilerGenerated]
		private readonly ILoadedContent[] _003CContent_003Ek__BackingField;

		public ILoadedContent[] Content
		{
			[CompilerGenerated]
			get
			{
				return _003CContent_003Ek__BackingField;
			}
		}

		public LoadedContentScope(ILoadedContent[] content)
		{
		}
	}
}
