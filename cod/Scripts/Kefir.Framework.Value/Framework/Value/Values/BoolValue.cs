using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.Value.Values
{
	[NullableContext(1)]
	[Nullable(0)]
	public class BoolValue : StructValue<bool>
	{
		public static readonly BoolValue True;

		public static readonly BoolValue False;

		private BoolValue(bool value)
			: base(false)
		{
		}

		public override bool AsBool()
		{
			return false;
		}

		public override byte AsByte()
		{
			return 0;
		}

		public override short AsShort()
		{
			return 0;
		}

		public override int AsInt()
		{
			return 0;
		}

		public override long AsLong()
		{
			return 0L;
		}

		public override float AsFloat()
		{
			return 0f;
		}

		public override double AsDouble()
		{
			return 0.0;
		}

		public override string AsString()
		{
			return null;
		}

		public override void Write(IStream stream)
		{
		}
	}
}
