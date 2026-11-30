using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct TypeReference
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly uint _treatmentAndRowId;

		private int RowId
		{
			get
			{
				return 0;
			}
		}

		private TypeRefTreatment Treatment
		{
			get
			{
				return TypeRefTreatment.None;
			}
		}

		private TypeReferenceHandle Handle
		{
			get
			{
				return default(TypeReferenceHandle);
			}
		}

		public EntityHandle ResolutionScope
		{
			get
			{
				return default(EntityHandle);
			}
		}

		public StringHandle Name
		{
			get
			{
				return default(StringHandle);
			}
		}

		public StringHandle Namespace
		{
			get
			{
				return default(StringHandle);
			}
		}

		internal TypeRefSignatureTreatment SignatureTreatment
		{
			get
			{
				return TypeRefSignatureTreatment.None;
			}
		}

		[NullableContext(1)]
		internal TypeReference(System.Reflection.Metadata.MetadataReader reader, uint treatmentAndRowId)
		{
			_reader = null;
			_treatmentAndRowId = 0u;
		}

		private EntityHandle GetProjectedResolutionScope()
		{
			return default(EntityHandle);
		}

		private StringHandle GetProjectedName()
		{
			return default(StringHandle);
		}

		private StringHandle GetProjectedNamespace()
		{
			return default(StringHandle);
		}

		private TypeRefSignatureTreatment GetProjectedSignatureTreatment()
		{
			return TypeRefSignatureTreatment.None;
		}
	}
}
