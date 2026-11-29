using System;
using System.Runtime.Serialization;

namespace Tripolygon.UModeler.Models;

[Serializable]
public class UMPropertyOutOfRangeException : UMPropertyException, ISerializable
{
	private static string rangeMessage;

	private object actualValue;

	public override string Message => null;

	public virtual object ActualValue => null;

	private static string RangeMessage => null;

	public UMPropertyOutOfRangeException()
	{
	}

	public UMPropertyOutOfRangeException(string propertyName)
	{
	}

	public UMPropertyOutOfRangeException(string propertyName, string message)
	{
	}

	public UMPropertyOutOfRangeException(string message, Exception innerException)
	{
	}

	public UMPropertyOutOfRangeException(string propertyName, object actualValue, string message)
	{
	}

	protected UMPropertyOutOfRangeException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
