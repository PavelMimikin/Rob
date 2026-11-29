namespace System.Reflection.Metadata;

internal readonly struct MethodDebugInformation
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private MethodDebugInformationHandle Handle => default;

	public BlobHandle SequencePointsBlob => default;

	public DocumentHandle Document => default;

	public StandaloneSignatureHandle LocalSignature => default;

	internal MethodDebugInformation(MetadataReader reader, MethodDebugInformationHandle handle)
	{
	}

	public SequencePointCollection GetSequencePoints()
	{
		return default;
	}

	public MethodDefinitionHandle GetStateMachineKickoffMethod()
	{
		return default;
	}
}
