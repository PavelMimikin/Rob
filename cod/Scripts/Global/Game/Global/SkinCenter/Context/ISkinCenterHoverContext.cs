namespace Game.Global.SkinCenter.Context
{
	public interface ISkinCenterHoverContext
	{
		bool IsBeganHover { get; set; }

		void OnBeginHover();
	}
}
