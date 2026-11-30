using System.Runtime.CompilerServices;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
	{
		private readonly XmlElement _element;

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public XmlElementWrapper(XmlElement element)
			: base(null)
		{
		}

		public void SetAttributeNode(IXmlNode attribute)
		{
		}

		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return null;
		}
	}
}
