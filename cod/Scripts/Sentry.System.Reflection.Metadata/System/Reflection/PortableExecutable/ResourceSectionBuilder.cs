using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	internal abstract class ResourceSectionBuilder
	{
		[NullableContext(1)]
		protected internal abstract void Serialize(BlobBuilder builder, SectionLocation location);
	}
}
