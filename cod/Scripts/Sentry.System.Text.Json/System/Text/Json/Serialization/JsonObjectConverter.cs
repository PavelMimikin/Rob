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

		internal sealed override Type ElementType
		{
			get
			{
				return null;
			}
		}

		protected sealed override ConverterStrategy GetDefaultConverterStrategy()
		{
			return ConverterStrategy.None;
		}
	}
}
