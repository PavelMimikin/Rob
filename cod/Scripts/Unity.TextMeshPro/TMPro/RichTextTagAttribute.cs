namespace TMPro
{
	internal struct RichTextTagAttribute
	{
		public int nameHashCode;

		public int valueHashCode;

		public TagValueType valueType;

		public int valueStartIndex;

		public int valueLength;

		public TagUnitType unitType;

		private static readonly RichTextTagAttribute k_Default;

		public static RichTextTagAttribute Default
		{
			get
			{
				return default(RichTextTagAttribute);
			}
		}
	}
}
