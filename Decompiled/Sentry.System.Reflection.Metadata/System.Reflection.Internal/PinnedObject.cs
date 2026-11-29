using System.Runtime.InteropServices;

namespace System.Reflection.Internal;

internal sealed class PinnedObject : CriticalDisposableObject
{
	private GCHandle _handle;

	private int _isValid;

	public unsafe byte* Pointer => null;

	public PinnedObject(object obj)
	{
	}

	protected override void Release()
	{
	}
}
