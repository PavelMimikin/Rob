using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct SceneAdapter
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public SceneAdapter(string name)
		{
			_003CName_003Ek__BackingField = null;
		}
	}
}
