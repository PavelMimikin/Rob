using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXCommandExecutedEventArgs : UMXCommandEventArgs
	{
		[CompilerGenerated]
		private readonly bool _003CIsRedoing_003Ek__BackingField;

		public bool IsRedoing
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRedoing_003Ek__BackingField;
			}
		}

		public UMXCommandExecutedEventArgs(object commandObject, string commandName, bool isRedoing)
			: base(null, null)
		{
		}
	}
}
