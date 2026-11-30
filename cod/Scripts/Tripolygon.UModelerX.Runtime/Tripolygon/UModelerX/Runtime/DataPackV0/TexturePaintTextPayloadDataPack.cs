using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct TexturePaintTextPayloadDataPack
	{
		[Key(0)]
		public string textContent;

		[Key(1)]
		public string textFontIdentifier;

		[Key(2)]
		public int textFontSize;

		[Key(3)]
		public bool textBold;

		[Key(4)]
		public bool textItalic;

		[Key(5)]
		public int textAlignment;

		[Key(6)]
		public Vector4 textColor;

		[Key(7)]
		public Vector4 textBoxRect;

		public void CopyFrom(TexturePaintLayer layer)
		{
		}

		public void ApplyTo(TexturePaintLayer layer)
		{
		}
	}
}
