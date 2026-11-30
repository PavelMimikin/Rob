using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.Value.Values
{
	public class ShortValue : FormattableValue<short>
	{
		public ShortValue(short value)
			: base((short)0)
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

		[NullableContext(1)]
		public override void Write(IStream stream)
		{
		}
	}
}
