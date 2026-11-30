using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class XDocumentTypeWrapper : XObjectWrapper, IXmlDocumentType, IXmlNode
	{
		[Nullable(1)]
		private readonly XDocumentType _documentType;

		[Nullable(1)]
		public string Name
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public string System
		{
			get
			{
				return null;
			}
		}

		public string Public
		{
			get
			{
				return null;
			}
		}

		public string InternalSubset
		{
			get
			{
				return null;
			}
		}

		public override string LocalName
		{
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public XDocumentTypeWrapper(XDocumentType documentType)
			: base(null)
		{
		}
	}
}
