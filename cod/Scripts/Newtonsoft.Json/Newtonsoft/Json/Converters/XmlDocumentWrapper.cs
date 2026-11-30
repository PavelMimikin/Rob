using System.Runtime.CompilerServices;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class XmlDocumentWrapper : XmlNodeWrapper, IXmlDocument, IXmlNode
	{
		private readonly XmlDocument _document;

		[Nullable(2)]
		public IXmlElement DocumentElement
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public XmlDocumentWrapper(XmlDocument document)
			: base(null)
		{
		}

		public IXmlNode CreateComment([Nullable(2)] string data)
		{
			return null;
		}

		public IXmlNode CreateTextNode([Nullable(2)] string text)
		{
			return null;
		}

		public IXmlNode CreateCDataSection([Nullable(2)] string data)
		{
			return null;
		}

		public IXmlNode CreateWhitespace([Nullable(2)] string text)
		{
			return null;
		}

		public IXmlNode CreateSignificantWhitespace([Nullable(2)] string text)
		{
			return null;
		}

		public IXmlNode CreateXmlDeclaration(string version, [Nullable(2)] string encoding, [Nullable(2)] string standalone)
		{
			return null;
		}

		[NullableContext(2)]
		public IXmlNode CreateXmlDocumentType([Nullable(1)] string name, string publicId, string systemId, string internalSubset)
		{
			return null;
		}

		public IXmlNode CreateProcessingInstruction(string target, string data)
		{
			return null;
		}

		public IXmlElement CreateElement(string elementName)
		{
			return null;
		}

		public IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			return null;
		}

		public IXmlNode CreateAttribute(string name, [Nullable(2)] string value)
		{
			return null;
		}

		public IXmlNode CreateAttribute(string qualifiedName, [Nullable(2)] string namespaceUri, [Nullable(2)] string value)
		{
			return null;
		}
	}
}
