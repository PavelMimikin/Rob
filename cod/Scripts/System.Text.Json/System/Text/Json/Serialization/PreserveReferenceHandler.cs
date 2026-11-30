namespace System.Text.Json.Serialization
{
	internal sealed class PreserveReferenceHandler : ReferenceHandler
	{
		public override ReferenceResolver CreateResolver()
		{
			return null;
		}

		internal override ReferenceResolver CreateResolver(bool writing)
		{
			return null;
		}
	}
}
