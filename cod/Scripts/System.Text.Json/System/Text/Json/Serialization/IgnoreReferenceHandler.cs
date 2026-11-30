namespace System.Text.Json.Serialization
{
	internal sealed class IgnoreReferenceHandler : ReferenceHandler
	{
		public override ReferenceResolver CreateResolver()
		{
			return null;
		}
	}
}
