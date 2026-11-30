namespace System.Text.Json
{
	internal enum StackFrameObjectState : byte
	{
		None = 0,
		StartToken = 1,
		ReadMetadata = 2,
		ConstructorArguments = 3,
		CreatedObject = 4,
		ReadElements = 5,
		EndToken = 6,
		EndTokenValidation = 7
	}
}
