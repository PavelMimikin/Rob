namespace System.Text.Json.Serialization
{
	internal abstract class JsonObjectConverter<T> : JsonResumableConverter<T>
	{
		internal override bool CanPopulate
		{
			get
			{
				return false;
			}
		}

		protected sealed override ConverterStrategy GetDefaultConverterStrategy()
		{
			return ConverterStrategy.None;
		}
	}
}
