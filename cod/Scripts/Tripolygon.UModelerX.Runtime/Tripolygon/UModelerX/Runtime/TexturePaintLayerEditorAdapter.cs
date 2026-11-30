using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class TexturePaintLayerEditorAdapter
	{
		[CompilerGenerated]
		private readonly TexturePaintLayer _003CLayer_003Ek__BackingField;

		public TexturePaintLayer Layer
		{
			[CompilerGenerated]
			get
			{
				return _003CLayer_003Ek__BackingField;
			}
		}

		protected TexturePaintLayerEditorAdapter(TexturePaintLayer layer)
		{
		}

		public static TexturePaintLayerEditorAdapter Create(TexturePaintLayer layer, string category)
		{
			return null;
		}
	}
}
