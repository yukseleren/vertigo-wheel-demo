namespace WheelGame.UI
{
    /// <summary>
    /// Marker base for passive views. Views expose plain C# events and setter
    /// methods; they never contain game rules (humble object pattern).
    /// Button listeners are added in code (Awake), never via the Inspector.
    /// </summary>
    public abstract class UIView : AutoBoundBehaviour
    {
    }
}
