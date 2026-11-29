using Unity.Collections;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

public struct FixedAttachmentArray<DataType> where DataType : struct
{
	public static FixedAttachmentArray<DataType> Empty;

	public const int MaxAttachments = 8;

	private DataType a0 = default;

	private DataType a1 = default;

	private DataType a2 = default;

	private DataType a3 = default;

	private DataType a4 = default;

	private DataType a5 = default;

	private DataType a6 = default;

	private DataType a7 = default;

	private int activeAttachments = 0;

	public int size => 0;

	public ref DataType this[int index]
	{
		get
		{
			throw null;
		}
	}

	public FixedAttachmentArray(int numAttachments)
	{
	}

	public FixedAttachmentArray(DataType[] attachments)
	{
	}

	public FixedAttachmentArray(NativeArray<DataType> attachments)
	{
	}

	public void Clear()
	{
	}

	public int Add(in DataType data)
	{
		return 0;
	}
}
