using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WheelGame.UI
{
    /// <summary>
    /// Resolves every [AutoBind] field of a component by GameObject name.
    /// Called from OnValidate (editor time), so builds carry the serialized
    /// references and pay zero reflection cost at runtime.
    /// </summary>
    public static class AutoBinder
    {
        private const BindingFlags FieldFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        /// <summary>Returns how many fields were (re)assigned.</summary>
        public static int BindAll(MonoBehaviour host)
        {
            if (host == null)
                return 0;

            int changed = 0;
            for (Type type = host.GetType(); type != null && type != typeof(MonoBehaviour); type = type.BaseType)
            {
                foreach (FieldInfo field in type.GetFields(FieldFlags))
                {
                    var attribute = field.GetCustomAttribute<AutoBindAttribute>();
                    if (attribute == null)
                        continue;

                    if (!typeof(Component).IsAssignableFrom(field.FieldType))
                    {
                        Debug.LogError($"[AutoBind] {type.Name}.{field.Name} is not a Component field.", host);
                        continue;
                    }

                    Component resolved = Resolve(host, field.FieldType, attribute);
                    if (resolved == null)
                    {
                        Debug.LogWarning(
                            $"[AutoBind] Could not find '{attribute.ObjectName}' ({field.FieldType.Name}) for {type.Name}.{field.Name}.",
                            host);
                        continue;
                    }

                    if (!ReferenceEquals(field.GetValue(host), resolved))
                    {
                        field.SetValue(host, resolved);
                        changed++;
                    }
                }
            }

            return changed;
        }

        private static Component Resolve(MonoBehaviour host, Type fieldType, AutoBindAttribute attribute)
        {
            switch (attribute.Scope)
            {
                case AutoBindScope.Self:
                    return host.GetComponent(fieldType);

                case AutoBindScope.Children:
                {
                    Transform match = FindDeep(host.transform, attribute.ObjectName);
                    return match != null ? match.GetComponent(fieldType) : null;
                }

                case AutoBindScope.Scene:
                {
                    // Includes inactive objects (popups start disabled); excludes assets.
                    foreach (Object candidate in Object.FindObjectsOfType(fieldType, true))
                    {
                        var component = (Component)candidate;
                        if (component.gameObject.name == attribute.ObjectName && component.gameObject.scene.IsValid())
                            return component;
                    }
                    return null;
                }

                default:
                    return null;
            }
        }

        /// <summary>Breadth-first name search through all descendants, inactive included.</summary>
        public static Transform FindDeep(Transform root, string name)
        {
            var queue = new Queue<Transform>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                Transform current = queue.Dequeue();
                if (current != root && current.name == name)
                    return current;

                for (int i = 0; i < current.childCount; i++)
                    queue.Enqueue(current.GetChild(i));
            }

            return null;
        }
    }
}
