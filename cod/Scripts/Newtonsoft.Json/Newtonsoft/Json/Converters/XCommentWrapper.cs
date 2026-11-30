using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class XCommentWrapper : XObjectWrapper
	{
		[Nullable(1)]
		private XComment Text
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

		public override IXmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public XCommentWrapper(XComment text)
			: base(null)
		{
		}
	}
}
