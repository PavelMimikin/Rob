namespace Game.Global.Dithering
{
	public interface IDitheringView
	{
		void EnableDitheringWithAlpha(float alpha);

		void DisableDithering();

		void InvalidateAlpha();
	}
}
