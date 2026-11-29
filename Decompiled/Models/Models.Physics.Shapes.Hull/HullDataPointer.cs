using System.Runtime.CompilerServices;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.Shapes.Hull;

public readonly struct HullDataPointer(HullShapeData[] data, int index)
{
	private readonly HullShapeData[] _data = null;

	private readonly int _index = 0;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref HullShapeData GetRef()
	{
		throw null;
	}
}
