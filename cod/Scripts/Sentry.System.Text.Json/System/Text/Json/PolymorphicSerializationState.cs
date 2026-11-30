namespace System.Text.Json
{
	internal enum PolymorphicSerializationState : byte
	{
		None = 0,
		PolymorphicReEntryStarted = 1,
		PolymorphicReEntrySuspended = 2,
		PolymorphicReEntryNotFound = 3
	}
}
