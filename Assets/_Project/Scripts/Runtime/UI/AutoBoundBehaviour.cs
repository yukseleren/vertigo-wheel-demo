using UnityEngine;

namespace WheelGame.UI
{
    /// <summary>
    /// Base for every behaviour that uses [AutoBind]. OnValidate runs in the editor
    /// whenever the component is added or a value changes, keeping references in
    /// sync with the hierarchy automatically.
    /// </summary>
    public abstract class AutoBoundBehaviour : MonoBehaviour
    {
#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (Application.isPlaying)
                return;

            if (AutoBinder.BindAll(this) > 0)
                UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
