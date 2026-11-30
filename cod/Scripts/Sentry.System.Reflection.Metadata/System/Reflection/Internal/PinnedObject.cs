using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal
{
	internal sealed class PinnedObject : System.Reflection.Internal.CriticalDisposableObject
	{
		private GCHandle _handle;

		private int _isValid;

		public unsafe byte* Pointer
		{
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public PinnedObject(object obj)
		{
		}

		protected override void Release()
		{
		}
	}
}
