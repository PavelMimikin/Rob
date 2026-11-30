using System.Runtime.CompilerServices;

namespace Content
{
	public sealed class ContentContext
	{
		private static ContentContext _instance;

		[CompilerGenerated]
		private readonly PoolRegistry _003CPoolRegistry_003Ek__BackingField;

		public PoolRegistry PoolRegistry
		{
			[CompilerGenerated]
			get
			{
				return _003CPoolRegistry_003Ek__BackingField;
			}
		}

		public static ContentContext Instance
		{
			get
			{
				return null;
			}
		}
	}
}
