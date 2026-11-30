using System;
using System.Runtime.CompilerServices;

namespace Framework.Value.Stream
{
	public interface IStream
	{
		void Write(bool value);

		void Write(byte value);

		void Write(short value);

		void Write(int value);

		void Write(long value);

		void Write(float value);

		void Write(double value);

		[NullableContext(1)]
		void Write(string value);

		void Write(ReadOnlySpan<byte> value);

		void BeginMap(uint capacity);

		void EndMap();

		void BeginList(uint capacity);

		void EndList();

		void WriteNull();
	}
}
