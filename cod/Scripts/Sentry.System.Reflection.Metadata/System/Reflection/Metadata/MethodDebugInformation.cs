using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct MethodDebugInformation
	{
		private readonly System.Reflection.Metadata.MetadataReader _reader;

		private readonly int _rowId;

		private System.Reflection.Metadata.MethodDebugInformationHandle Handle
		{
			get
			{
				return default(System.Reflection.Metadata.MethodDebugInformationHandle);
			}
		}

		public System.Reflection.Metadata.BlobHandle SequencePointsBlob
		{
			get
			{
				return default(System.Reflection.Metadata.BlobHandle);
			}
		}

		public System.Reflection.Metadata.DocumentHandle Document
		{
			get
			{
				return default(System.Reflection.Metadata.DocumentHandle);
			}
		}

		public StandaloneSignatureHandle LocalSignature
		{
			get
			{
				return default(StandaloneSignatureHandle);
			}
		}

		[NullableContext(1)]
		internal MethodDebugInformation(System.Reflection.Metadata.MetadataReader reader, System.Reflection.Metadata.MethodDebugInformationHandle handle)
		{
			_reader = null;
			_rowId = 0;
		}

		public System.Reflection.Metadata.SequencePointCollection GetSequencePoints()
		{
			return default(System.Reflection.Metadata.SequencePointCollection);
		}

		public System.Reflection.Metadata.MethodDefinitionHandle GetStateMachineKickoffMethod()
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}
	}
}
