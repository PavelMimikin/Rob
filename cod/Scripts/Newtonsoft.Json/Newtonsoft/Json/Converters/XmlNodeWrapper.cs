using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class XmlNodeWrapper : IXmlNode
	{
		[Nullable(1)]
		private readonly XmlNode _node;

		[Nullable(new byte[] { 2, 1 })]
		private List<IXmlNode> _childNodes;

		[Nullable(new byte[] { 2, 1 })]
		private List<IXmlNode> _attributes;

		public object WrappedNode
		{
			get
			{
				return null;
			}
		}

		public XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.None;
			}
		}

		public virtual string LocalName
		{
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public List<IXmlNode> ChildNodes
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		protected virtual bool HasChildNodes
		{
			get
			{
				return false;
			}
		}

		[Nullable(1)]
		public List<IXmlNode> Attributes
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		private bool HasAttributes
		{
			get
			{
				return false;
			}
		}

		public IXmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		public string Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string NamespaceUri
		{
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public XmlNodeWrapper(XmlNode node)
		{
		}

		[NullableContext(1)]
		internal static IXmlNode WrapNode(XmlNode node)
		{
			return null;
		}

		[NullableContext(1)]
		public IXmlNode AppendChild(IXmlNode newChild)
		{
			return null;
		}
	}
}
