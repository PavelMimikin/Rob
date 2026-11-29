using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text;

[DefaultMember("Item")]
internal ref struct ValueStringBuilder(Span<char> initialBuffer)
{
	private char[] _arrayToReturnToPool = null;

	private Span<char> _chars = default;

	private int _pos = 0;

	public int Length => 0;

	public override string ToString()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Append(string s)
	{
	}

	private void AppendSlow(string s)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Grow(int additionalCapacityBeyondPos)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Dispose()
	{
	}
}
