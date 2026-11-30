namespace Tripolygon.UModelerX.Runtime
{
	public interface ITexturePaintPropertyCommand
	{
		TexturePaintData PropertyPaintData { get; }

		void CommandExecute();
	}
}
