using UnityEditor;
using UnityEditor.SceneManagement;

namespace Rob.Practice.Editor
{
    internal static class PracticeMenu
    {
        [MenuItem("Tools/Rob/Открыть полигон")]
        static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene("Assets/RobPractice/Practice.unity");
        }

        [MenuItem("Tools/Rob/Открыть полигон", true)]
        static bool CanOpen() => !EditorApplication.isPlayingOrWillChangePlaymode;
    }
}
