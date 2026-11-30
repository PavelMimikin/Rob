using System.Runtime.CompilerServices;

namespace Framework.Core.Identified
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class Identified : IIdentified
	{
		[CompilerGenerated]
		private readonly string _003CId_003Ek__BackingField;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		protected Identified(string id)
		{
		}
	}
}
