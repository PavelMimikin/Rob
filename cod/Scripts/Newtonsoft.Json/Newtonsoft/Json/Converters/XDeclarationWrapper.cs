using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
	{
		[Nullable(1)]
		[CompilerGenerated]
		private readonly XDeclaration _003CDeclaration_003Ek__BackingField;

		[Nullable(1)]
		internal XDeclaration Declaration
		{
			[NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return _003CDeclaration_003Ek__BackingField;
			}
		}

		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.None;
			}
		}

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
		public XDeclarationWrapper(XDeclaration declaration)
			: base(null)
		{
		}
	}
}
