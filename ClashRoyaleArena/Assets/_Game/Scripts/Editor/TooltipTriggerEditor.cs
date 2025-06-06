using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TooltipTrigger)), CanEditMultipleObjects]
public class TooltipTriggerEditor : Editor
{
    private TooltipTrigger _tooltipTrigger;

    private void OnEnable()
    {
        _tooltipTrigger = (TooltipTrigger)target;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawDefaultInspector();

        using (new EditorGUI.DisabledGroupScope(!Application.isPlaying))
        {
            if (GUILayout.Button("Update target"))
            {
                _tooltipTrigger.SetTarget();
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}
