using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class XContainerWrapper : XObjectWrapper
	{
		[Nullable(new byte[] { 2, 1 })]
		private List<IXmlNode> _childNodes;

		private XContainer Container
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

		protected virtual bool HasChildNodes
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		public override IXmlNode ParentNode
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public XContainerWrapper(XContainer container)
			: base(null)
		{
		}

		internal static IXmlNode WrapNode(XObject node)
		{
			return null;
		}

		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			return null;
		}
	}
}
