using UnityEditor;

[CustomEditor(typeof(MyTween))]
public class MyTweenEditor : Editor {

    SerializedProperty _tweenType;
    SerializedProperty _loopType;
    SerializedProperty _easeType;
    SerializedProperty _curve;
    SerializedProperty _tweenStyle;
    SerializedProperty _vector3;
    SerializedProperty _color;
    SerializedProperty _tweenTime;
    SerializedProperty _tweenSpeed;
    SerializedProperty _islocal;
    SerializedProperty _delayTime;
    SerializedProperty _loopTimes;
    SerializedProperty _resetWhenDisable;
    SerializedProperty _event;

    void OnEnable()
    {
        _tweenType = serializedObject.FindProperty("_tweenType");
        _loopType = serializedObject.FindProperty("_loopType");
        _easeType = serializedObject.FindProperty("_easeType");
        _curve = serializedObject.FindProperty("_curve");
        _tweenStyle = serializedObject.FindProperty("_tweenStyle");
        _vector3 = serializedObject.FindProperty("_vector3");
        _color = serializedObject.FindProperty("_color");
        _tweenTime = serializedObject.FindProperty("_tweenTime");
        _tweenSpeed = serializedObject.FindProperty("_tweenSpeed");
        _islocal = serializedObject.FindProperty("_islocal");
        _delayTime = serializedObject.FindProperty("_delayTime");
        _loopTimes = serializedObject.FindProperty("_loopTimes");
        _resetWhenDisable = serializedObject.FindProperty("_resetWhenDisable");
        _event = serializedObject.FindProperty("_event");
    }

    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();

        EditorGUILayout.PropertyField(_tweenType);
        EditorGUILayout.PropertyField(_loopType);
        EditorGUILayout.PropertyField(_easeType);

        if(_easeType.enumNames[_easeType.enumValueIndex].Equals("curve"))
        {
            EditorGUILayout.PropertyField(_curve);
        }

        EditorGUILayout.PropertyField(_tweenStyle);

        if(_tweenType.enumValueIndex == 6 || _tweenType.enumValueIndex == 7) //是color变化
        {
            EditorGUILayout.PropertyField(_color);
        }
        else //是Vector3变化
        {
            EditorGUILayout.PropertyField(_vector3);
        }

        if(_tweenStyle.enumValueIndex == 1) //是速度变化
        {
            EditorGUILayout.PropertyField(_tweenSpeed);
        }
        else //是时间变化
        {
            EditorGUILayout.PropertyField(_tweenTime);
        }

        EditorGUILayout.PropertyField(_islocal);
        EditorGUILayout.PropertyField(_delayTime);

        if(_loopType.enumValueIndex != 0) //循环
        {
            EditorGUILayout.PropertyField(_loopTimes);
        }

        EditorGUILayout.PropertyField(_resetWhenDisable);
        EditorGUILayout.PropertyField(_event);

        serializedObject.ApplyModifiedProperties();
    }
}
