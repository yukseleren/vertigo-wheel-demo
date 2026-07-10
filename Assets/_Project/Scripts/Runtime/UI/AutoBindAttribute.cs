using System;

namespace WheelGame.UI
{
    public enum AutoBindScope
    {
        /// <summary>Resolve on the host GameObject itself.</summary>
        Self,

        /// <summary>Resolve by name among the host's descendants (default).</summary>
        Children,

        /// <summary>Resolve by name anywhere in the loaded scene (incl. inactive objects).</summary>
        Scene
    }

    /// <summary>
    /// Marks a serialized Component field to be resolved automatically from
    /// OnValidate in the editor (see <see cref="AutoBinder"/>). This satisfies the
    /// "button references set from OnValidate editor code" rule and removes all
    /// manual drag-and-drop wiring.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class AutoBindAttribute : Attribute
    {
        public string ObjectName { get; }
        public AutoBindScope Scope { get; }

        public AutoBindAttribute(string objectName, AutoBindScope scope = AutoBindScope.Children)
        {
            if (string.IsNullOrEmpty(objectName))
                throw new ArgumentException("Name-based bindings need an object name.", nameof(objectName));
            if (scope == AutoBindScope.Self)
                throw new ArgumentException("Self bindings take no name; use [AutoBind(AutoBindScope.Self)].", nameof(scope));

            ObjectName = objectName;
            Scope = scope;
        }

        /// <summary>Name-less overload for <see cref="AutoBindScope.Self"/> bindings.</summary>
        public AutoBindAttribute(AutoBindScope scope)
        {
            if (scope != AutoBindScope.Self)
                throw new ArgumentException("Only Self-scope bindings may omit the object name.", nameof(scope));

            ObjectName = null;
            Scope = scope;
        }
    }
}
