namespace System.Text.Json
{
	internal enum ConsumeNumberResult : byte
	{
		Success = 0,
		OperationIncomplete = 1,
		NeedMoreData = 2
	}
}
