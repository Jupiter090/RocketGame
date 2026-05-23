using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(AchievementSystem))]
public class AchievementSystemDrawer : Editor
{
    
    
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty achievementsUI = serializedObject.FindProperty("achievementUI");
        SerializedProperty type = serializedObject.FindProperty("typeToShow");
        SerializedProperty achievementsToastUI = serializedObject.FindProperty("achievementToastUI");
        SerializedProperty listOfAchievements = serializedObject.FindProperty("achievements");

        EditorGUILayout.PropertyField(achievementsUI);
        EditorGUILayout.PropertyField(achievementsToastUI);
        EditorGUILayout.PropertyField(type);

        listOfAchievements.isExpanded = EditorGUILayout.Foldout(listOfAchievements.isExpanded, listOfAchievements.displayName, true);
        
        if (!listOfAchievements.isExpanded)
        {
            serializedObject.ApplyModifiedProperties();
            return;
        }
        
        EditorGUI.indentLevel++;
        listOfAchievements.arraySize = EditorGUILayout.IntField("Size", listOfAchievements.arraySize);

        for (int i = 0; i < listOfAchievements.arraySize; i++)
        {
            SerializedProperty achievement = listOfAchievements.GetArrayElementAtIndex(i);
            SerializedProperty achievementType = achievement.FindPropertyRelative("type");

            if (type.enumValueIndex != achievementType.enumValueIndex)
            {
                continue;
            }

            EditorGUILayout.PropertyField(achievement);
        }
            
        EditorGUI.indentLevel--;
        
        serializedObject.ApplyModifiedProperties();
    }

}
