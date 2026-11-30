namespace Tripolygon.UModelerX.Runtime
{
	public interface IToolSetOwner
	{
		bool IsSuspended { get; }

		IEditorObject GetEditorObject();

		IEditorObject[] GetEditorObjects();
	}
}
