using System.Runtime.CompilerServices;

namespace UMX3rdParty.Clipper2Lib
{
	[NullableContext(1)]
	[Nullable(0)]
	public class RectClipLines64 : RectClip64
	{
		internal RectClipLines64(Rect64 rect)
			: base(default(Rect64))
		{
		}

		public new Paths64 Execute(Paths64 paths)
		{
			return null;
		}

		private Path64 GetPath([Nullable(2)] OutPt2 op)
		{
			return null;
		}

		private void ExecuteInternal(Path64 path)
		{
		}
	}
}
