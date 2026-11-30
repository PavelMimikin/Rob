using System.Runtime.CompilerServices;

namespace Utils.RenderersCullingSystem
{
	public class RenderersCullingRoomModel
	{
		[CompilerGenerated]
		private readonly RenderersCullingRoom _003CRoom_003Ek__BackingField;

		public RenderersCullingRoom Room
		{
			[CompilerGenerated]
			get
			{
				return _003CRoom_003Ek__BackingField;
			}
		}

		public bool IsCulled { get; set; }

		public RenderersCullingRoomModel(RenderersCullingRoom room)
		{
		}
	}
}
