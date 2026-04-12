using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;

[CustomPropertyDrawer(typeof(ShopItemBlueprint))]
public class ShopItemBlueprintDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        
        Rect pos = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        EditorGUI.PropertyField(pos, property);

        if (!property.isExpanded) return;

        pos.y += EditorGUIUtility.singleLineHeight * 0.5f;
        pos.height = EditorGUIUtility.singleLineHeight * 2.5f;
        SerializedProperty upgradeName = property.FindPropertyRelative("upgradeName");
        EditorGUI.PropertyField(pos, upgradeName);
        
        pos.y += EditorGUIUtility.singleLineHeight * 2f;
        SerializedProperty price = property.FindPropertyRelative("price");
        EditorGUI.PropertyField(pos, price);
        if (price.isExpanded)
        {
            pos.y += EditorGUIUtility.singleLineHeight * 3f;
            if (price.arraySize != 0) pos.y += (price.arraySize - 1) * EditorGUIUtility.singleLineHeight * 1.25f;
        }
        
        pos.y += EditorGUIUtility.singleLineHeight * 3f;
        SerializedProperty levelAffection = property.FindPropertyRelative("levelAffection");
        EditorGUI.PropertyField(pos, levelAffection);
        if (levelAffection.isExpanded)
        {
            pos.y += EditorGUIUtility.singleLineHeight * 3f;
            if (levelAffection.arraySize != 0) pos.y += (levelAffection.arraySize - 1) * EditorGUIUtility.singleLineHeight * 1.25f;
        }

        pos.y += EditorGUIUtility.singleLineHeight;
        pos.height = EditorGUIUtility.singleLineHeight;
        SerializedProperty useSpecialText = property.FindPropertyRelative("useSpecialText");
        EditorGUI.PropertyField(pos, useSpecialText);

        pos.y += EditorGUIUtility.singleLineHeight;
        SerializedProperty levelText = property.FindPropertyRelative("levelText");
        if (useSpecialText.boolValue)
        {
            EditorGUI.PropertyField(pos, levelText);
        }
        if (levelText.isExpanded)
        {
            pos.y += EditorGUIUtility.singleLineHeight * 3f;
            if (levelText.arraySize != 0) pos.y += (levelText.arraySize - 1) * EditorGUIUtility.singleLineHeight * 1.25f;
        }
        
        pos.y += EditorGUIUtility.singleLineHeight;
        pos.height = EditorGUIUtility.singleLineHeight;
        SerializedProperty maxUpgradeLvl = property.FindPropertyRelative("maxUpgradeLevel");
        EditorGUI.PropertyField(pos, maxUpgradeLvl);
        
        pos.height = EditorGUIUtility.singleLineHeight * 3;
        SerializedProperty upgradeDesc = property.FindPropertyRelative("upgradeDescriptionTxt");
        EditorGUI.PropertyField(pos, upgradeDesc);
        
        pos.height = EditorGUIUtility.singleLineHeight * 3;
        pos.y += EditorGUIUtility.singleLineHeight * 2f;
        SerializedProperty priceTxt = property.FindPropertyRelative("priceTxt");
        EditorGUI.PropertyField(pos, priceTxt);
        
        pos.height = EditorGUIUtility.singleLineHeight;
        pos.y += EditorGUIUtility.singleLineHeight * 3;
        SerializedProperty levelAffectionText = property.FindPropertyRelative("levelAffectionTxt");
        EditorGUI.PropertyField(pos, levelAffectionText);
        
        pos.y += EditorGUIUtility.singleLineHeight;
        SerializedProperty upgradeLvlTxt = property.FindPropertyRelative("upgradeLvlTxt");
        EditorGUI.PropertyField(pos, upgradeLvlTxt);
        
        pos.y += EditorGUIUtility.singleLineHeight;
        SerializedProperty buyBtn = property.FindPropertyRelative("buyButton");
        EditorGUI.PropertyField(pos, buyBtn);
        
        pos.y += EditorGUIUtility.singleLineHeight;
        SerializedProperty upgrade = property.FindPropertyRelative("upgrade");
        EditorGUI.PropertyField(pos, upgrade);
        
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight;

        if (!property.isExpanded) return EditorGUIUtility.singleLineHeight;
        height += EditorGUIUtility.singleLineHeight * 16;
        
        SerializedProperty price = property.FindPropertyRelative("price");
        if (price.isExpanded)
        {
            height += price.arraySize * EditorGUIUtility.singleLineHeight * 1.25f;
            if (price.arraySize == 0)
            {
                height += EditorGUIUtility.singleLineHeight * 2f;
            }
        }
        SerializedProperty levelAffection = property.FindPropertyRelative("levelAffection");
        if (levelAffection.isExpanded)
        {
            height += levelAffection.arraySize * EditorGUIUtility.singleLineHeight * 1.25f;
            if (levelAffection.arraySize == 0)
            {
                height += EditorGUIUtility.singleLineHeight * 2f;
            }
        }
        SerializedProperty useSpecialText = property.FindPropertyRelative("useSpecialText");
        if (useSpecialText.boolValue)
        {
            height += EditorGUIUtility.singleLineHeight;
            
        }
        SerializedProperty levelText = property.FindPropertyRelative("levelText");
        if (levelText.isExpanded)
        {
            height += EditorGUIUtility.singleLineHeight * 3f;
            if (levelText.arraySize != 0) height += (levelText.arraySize - 1) * EditorGUIUtility.singleLineHeight * 1.25f;
        }
        return base.GetPropertyHeight(property, label) + height;
    }
    
}