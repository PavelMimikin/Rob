using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class XAttributeWrapper : XObjectWrapper
	{
		[Nullable(1)]
		private XAttribute Attribute
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public override string Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override string LocalName
		{
			get
			{
				return null;
			}
		}

		public override string NamespaceUri
		{
			get
			{
				return null;
			}
		}

		public override IXmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public XAttributeWrapper(XAttribute attribute)
			: base(null)
		{
		}
	}
}
