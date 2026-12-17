
using UnityEditor;

[CustomEditor(typeof(LevelData))]
public class LevelDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        LevelData level = (LevelData)target;
        string problems = ((LevelData)target).FindProblems();

        if(problems == "")
        {
            EditorGUILayout.HelpBox("Every car has a way out.", MessageType.Info);
            EditorGUILayout.LabelField("Moves to finish+ " + level.CountMoves(), EditorStyles.boldLabel);
        }
        else
        {
            EditorGUILayout.HelpBox(problems, MessageType.Error);
        }
    }

}
