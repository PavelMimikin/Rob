namespace System.Reflection.Metadata;

internal interface ISZArrayTypeProvider<TType> where TType : notnull
{
	TType GetSZArrayType(TType elementType);
}
