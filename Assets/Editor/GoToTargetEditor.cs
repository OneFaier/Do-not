using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GoToTarget))]
public class GoToTargetEditor : Editor
{
    private int listeningIndex = -1;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        SerializedProperty keys = serializedObject.FindProperty("targetKeys");
        SerializedProperty targets = serializedObject.FindProperty("targets");
        if (listeningIndex >= Mathf.Min(keys.arraySize, targets.arraySize))
            listeningIndex = -1;

        CaptureKey(keys);

        DrawPropertiesExcluding(serializedObject, "targetKeys");
        EditorGUILayout.LabelField(keys.displayName, EditorStyles.boldLabel);
        int keyCount = Mathf.Min(keys.arraySize, targets.arraySize);
        for (int i = 0; i < keyCount; i++)
        {
            bool isListening = listeningIndex == i;
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PropertyField(
                    keys.GetArrayElementAtIndex(i),
                    new GUIContent($"Cible {i + 1}"));

                if (GUILayout.Button(isListening ? "Annuler" : "Écouter", GUILayout.Width(75)))
                {
                    GUI.FocusControl(null);
                    listeningIndex = isListening ? -1 : i;
                }
            }
        }

        if (listeningIndex >= 0)
            EditorGUILayout.HelpBox("Appuie sur la touche à assigner.", MessageType.Info);

        if (serializedObject.ApplyModifiedProperties())
            Repaint();
    }

    private void CaptureKey(SerializedProperty keys)
    {
        Event currentEvent = Event.current;
        if (listeningIndex < 0 || currentEvent.type != EventType.KeyDown ||
            currentEvent.keyCode == KeyCode.None)
            return;

        keys.GetArrayElementAtIndex(listeningIndex).intValue = (int)currentEvent.keyCode;
        listeningIndex = -1;
        currentEvent.Use();
    }
}
