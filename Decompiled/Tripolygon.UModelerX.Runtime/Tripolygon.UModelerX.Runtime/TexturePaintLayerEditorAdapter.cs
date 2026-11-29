namespace Tripolygon.UModelerX.Runtime;

public abstract class TexturePaintLayerEditorAdapter
{
	public TexturePaintLayer Layer { get; }

	protected TexturePaintLayerEditorAdapter(TexturePaintLayer layer)
	{
	}

	public static TexturePaintLayerEditorAdapter Create(TexturePaintLayer layer, string category)
	{
		return null;
	}
}
