namespace System.Text.Json
{
	internal enum ConsumeTokenResult : byte
	{
		Success = 0,
		NotEnoughDataRollBackState = 1,
		IncompleteNoRollBackNecessary = 2
	}
}
