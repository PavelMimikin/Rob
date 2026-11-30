namespace Tripolygon.UModeler.UI
{
	public interface IApplicationUtilityService
	{
		bool DisplayDialog(string title, string message, string ok);

		bool DisplayDialog(string title, string message, string ok, string cancel);

		int DisplayDialogComplex(string title, string message, string ok, string cancel, string alt);

		string SaveFilePanel(string title, string directory, string defaultName, string extension);

		void DisplayProgressBar(string title, string info, float progress);

		void ClearProgressBar();
	}
}
