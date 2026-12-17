// Place this file inside a folder named "Editor" (e.g. Assets/Editor/ButtonInspector.cs).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace lutilities.EditorAttributes
{
    /// <summary>
    /// Fallback inspector: draws the default inspector, then a button for every [Button] method.
    /// It only applies to types that have no custom editor of their own.
    /// If you have your own custom editor, call: new ButtonDrawer().Draw(targets);
    /// </summary>
    [CustomEditor(typeof(Object), true, isFallback = true)]
    [CanEditMultipleObjects]
    public class ButtonInspector : Editor
    {
        private readonly ButtonDrawer _drawer = new ButtonDrawer();

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            _drawer.Draw(targets);
        }
    }

    public class ButtonDrawer
    {
        private const BindingFlags Flags =
            BindingFlags.Instance | BindingFlags.Static |
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private static readonly Dictionary<Type, List<(MethodInfo method, ButtonAttribute attr)>> MethodCache = new();

        // Parameter values live per inspector instance, so they survive repaints.
        private readonly Dictionary<MethodInfo, object[]> _args = new();

        public void Draw(Object[] targets)
        {
            if (targets == null || targets.Length == 0 || targets[0] == null) return;

            var methods = GetButtonMethods(targets[0].GetType());
            if (methods.Count == 0) return;

            EditorGUILayout.Space(6);
            foreach (var (method, attr) in methods)
                DrawMethod(method, attr, targets);
        }

        private static List<(MethodInfo, ButtonAttribute)> GetButtonMethods(Type type)
        {
            if (MethodCache.TryGetValue(type, out var cached)) return cached;

            var list = new List<(MethodInfo, ButtonAttribute)>();
            // Walk the hierarchy so private methods of base classes are found too.
            for (var t = type; t != null && t != typeof(Object); t = t.BaseType)
            {
                foreach (var m in t.GetMethods(Flags))
                {
                    var attr = m.GetCustomAttribute<ButtonAttribute>(false);
                    if (attr == null) continue;

                    if (m.IsGenericMethodDefinition)
                    {
                        Debug.LogWarning($"[Button] {t.Name}.{m.Name}: generic methods are not supported.");
                        continue;
                    }

                    bool unsupported = false;
                    foreach (var p in m.GetParameters())
                        if (p.ParameterType.IsByRef || p.IsOut) unsupported = true;
                    if (unsupported)
                    {
                        Debug.LogWarning($"[Button] {t.Name}.{m.Name}: ref/out parameters are not supported.");
                        continue;
                    }

                    list.Add((m, attr));
                }
            }

            // Keep declaration order stable: base class methods first.
            list.Reverse();
            MethodCache[type] = list;
            return list;
        }

        private void DrawMethod(MethodInfo method, ButtonAttribute attr, Object[] targets)
        {
            string label = string.IsNullOrEmpty(attr.Name)
                ? ObjectNames.NicifyVariableName(method.Name)
                : attr.Name;

            var parameters = method.GetParameters();
            var args = GetArgs(method, parameters);

            if (parameters.Length > 0)
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            for (int i = 0; i < parameters.Length; i++)
            {
                string pLabel = ObjectNames.NicifyVariableName(parameters[i].Name);
                args[i] = DrawField(pLabel, parameters[i].ParameterType, args[i]);
            }

            bool clicked = attr.Height > 0
                ? GUILayout.Button(label, GUILayout.Height(attr.Height))
                : GUILayout.Button(label);

            if (parameters.Length > 0)
                EditorGUILayout.EndVertical();

            if (clicked)
                Invoke(method, args, targets);
        }

        private object[] GetArgs(MethodInfo method, ParameterInfo[] parameters)
        {
            if (_args.TryGetValue(method, out var args)) return args;

            args = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                var p = parameters[i];
                if (p.HasDefaultValue && p.DefaultValue != DBNull.Value && p.DefaultValue != null)
                    args[i] = p.DefaultValue;
                else if (p.ParameterType == typeof(string))
                    args[i] = string.Empty;
                else if (p.ParameterType.IsValueType)
                    args[i] = Activator.CreateInstance(p.ParameterType);
                else
                    args[i] = null;
            }
            _args[method] = args;
            return args;
        }

        private static void Invoke(MethodInfo method, object[] args, Object[] targets)
        {
            if (method.IsStatic)
            {
                Run(method, null, args, null);
                return;
            }

            foreach (var target in targets)
            {
                if (target == null) continue;
                Undo.RecordObject(target, ObjectNames.NicifyVariableName(method.Name));
                Run(method, target, args, target);
                EditorUtility.SetDirty(target);
            }
        }

        private static void Run(MethodInfo method, object target, object[] args, Object context)
        {
            try
            {
                var result = method.Invoke(target, args);
                if (method.ReturnType != typeof(void) && result != null && result is not IEnumerator)
                    Debug.Log($"{method.Name} returned: {result}", context);
            }
            catch (TargetInvocationException e)
            {
                Debug.LogException(e.InnerException ?? e, context);
            }
        }

        private static object DrawField(string label, Type type, object value)
        {
            if (type == typeof(int)) return EditorGUILayout.IntField(label, value is int i ? i : 0);
            if (type == typeof(long)) return EditorGUILayout.LongField(label, value is long l ? l : 0L);
            if (type == typeof(float)) return EditorGUILayout.FloatField(label, value is float f ? f : 0f);
            if (type == typeof(double)) return EditorGUILayout.DoubleField(label, value is double d ? d : 0d);
            if (type == typeof(bool)) return EditorGUILayout.Toggle(label, value is bool b && b);
            if (type == typeof(string)) return EditorGUILayout.TextField(label, value as string ?? string.Empty);
            if (type == typeof(Vector2)) return EditorGUILayout.Vector2Field(label, value is Vector2 v2 ? v2 : default);
            if (type == typeof(Vector3)) return EditorGUILayout.Vector3Field(label, value is Vector3 v3 ? v3 : default);
            if (type == typeof(Vector4)) return EditorGUILayout.Vector4Field(label, value is Vector4 v4 ? v4 : default);
            if (type == typeof(Color)) return EditorGUILayout.ColorField(label, value is Color c ? c : Color.white);
            if (type == typeof(AnimationCurve)) return EditorGUILayout.CurveField(label, value as AnimationCurve ?? new AnimationCurve());

            if (type.IsEnum)
            {
                var current = value as Enum ?? (Enum)Activator.CreateInstance(type);
                return type.IsDefined(typeof(FlagsAttribute), false)
                    ? EditorGUILayout.EnumFlagsField(label, current)
                    : EditorGUILayout.EnumPopup(label, current);
            }

            if (typeof(Object).IsAssignableFrom(type))
                return EditorGUILayout.ObjectField(label, value as Object, type, true);

            EditorGUILayout.HelpBox($"{label}: type '{type.Name}' is not supported.", MessageType.Warning);
            return value;
        }
    }
}
