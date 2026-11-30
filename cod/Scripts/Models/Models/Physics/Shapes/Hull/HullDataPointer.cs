using System.Runtime.CompilerServices;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.Shapes.Hull
{
	[IsReadOnly]
	public struct HullDataPointer
	{
		private readonly HullShapeData[] _data;

		private readonly int _index;

		public HullDataPointer(HullShapeData[] data, int index)
		{
			_data = null;
			_index = 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ref HullShapeData GetRef()
		{
			throw null;
		}
	}
}
