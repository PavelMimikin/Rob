namespace Game.Global.SkinCenter.Context
{
	public interface ISkinCenterSelectableContext
	{
		bool IsClicked { get; set; }

		void OnSelect();
	}
}
