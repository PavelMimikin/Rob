namespace System.Text.Json.Serialization
{
	internal enum JsonUnknownDerivedTypeHandling
	{
		FailSerialization = 0,
		FallBackToBaseType = 1,
		FallBackToNearestAncestor = 2
	}
}
