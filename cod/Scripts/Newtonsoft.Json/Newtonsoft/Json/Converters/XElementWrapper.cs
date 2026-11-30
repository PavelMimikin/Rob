using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class XElementWrapper : XContainerWrapper, IXmlElement, IXmlNode
	{
		[Nullable(new byte[] { 2, 1 })]
		private List<IXmlNode> _attributes;

		private XElement Element
		{
			get
			{
				return null;
			}
		}

		public override List<IXmlNode> Attributes
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		public override string Value
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		[Nullable(2)]
		public override string LocalName
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		public override string NamespaceUri
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public XElementWrapper(XElement element)
			: base(null)
		{
		}

		public void SetAttributeNode(IXmlNode attribute)
		{
		}

		private bool HasImplicitNamespaceAttribute(string namespaceUri)
		{
			return false;
		}

		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			return null;
		}

		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return null;
		}
	}
}
