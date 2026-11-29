using System;
using System.Collections.Generic;
using System.Text.Json;
using Framework.Value.Stream;

namespace Core;

internal class JsonValueStream : IStream
{
	private enum ContainerState
	{
		Array,
		ObjectKey,
		ObjectValue
	}

	private readonly Utf8JsonWriter _writer;

	private readonly Stack<ContainerState> _containers;

	private bool IsObjectKey => false;

	public JsonValueStream(Utf8JsonWriter writer)
	{
	}

	public void Write(bool value)
	{
	}

	public void Write(byte value)
	{
	}

	public void Write(short value)
	{
	}

	public void Write(int value)
	{
	}

	public void Write(long value)
	{
	}

	public void Write(float value)
	{
	}

	public void Write(double value)
	{
	}

	public void Write(string value)
	{
	}

	public void Write(ReadOnlySpan<byte> value)
	{
	}

	public void BeginMap(uint capacity)
	{
	}

	public void EndMap()
	{
	}

	public void BeginList(uint capacity)
	{
	}

	public void EndList()
	{
	}

	public void WriteNull()
	{
	}

	private void BeginValue()
	{
	}
}
