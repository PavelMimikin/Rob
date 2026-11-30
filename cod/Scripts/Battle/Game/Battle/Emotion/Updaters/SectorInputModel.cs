namespace Game.Battle.Emotion.Updaters
{
	public class SectorInputModel
	{
		public int HoverIndex { get; set; }

		public int PressedIndex { get; set; }

		public bool IsSectorPressed
		{
			get
			{
				return false;
			}
		}

		public bool IsClicked { get; set; }

		public int ClickedIndex { get; set; }

		public bool IsEnabled { get; set; }
	}
}
