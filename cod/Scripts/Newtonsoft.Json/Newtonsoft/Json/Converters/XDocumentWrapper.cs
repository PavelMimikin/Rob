using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class XDocumentWrapper : XContainerWrapper, IXmlDocument, IXmlNode
	{
		private XDocument Document
		{
			get
			{
				return null;
			}
		}

		public override List<IXmlNode> ChildNodes
		{
			get
			{
				return null;
			}
		}

		protected override bool HasChildNodes
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		public IXmlElement DocumentElement
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public XDocumentWrapper(XDocument document)
			: base(null)
		{
		}

		public IXmlNode CreateComment([Nullable(2)] string text)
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

		public IXmlNode CreateAttribute(string name, string value)
		{
			return null;
		}

		public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			return null;
		}

		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			return null;
		}
	}
}
