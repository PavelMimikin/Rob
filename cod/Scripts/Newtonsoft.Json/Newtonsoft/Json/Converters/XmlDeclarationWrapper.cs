using System.Runtime.CompilerServices;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
	{
		[Nullable(1)]
		private readonly XmlDeclaration _declaration;

		public string Version
		{
			get
			{
				return null;
			}
		}

		public string Encoding
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Standalone
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[NullableContext(1)]
		public XmlDeclarationWrapper(XmlDeclaration declaration)
			: base(null)
		{
		}
	}
}
