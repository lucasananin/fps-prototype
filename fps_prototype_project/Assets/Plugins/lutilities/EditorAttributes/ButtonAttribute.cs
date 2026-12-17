using System;

namespace lutilities.EditorAttributes
{
    /// <summary>
    /// Place this file anywhere OUTSIDE an "Editor" folder (e.g. Assets/Scripts/).
    /// Marks a method so it is drawn as a button in the Inspector.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class ButtonAttribute : Attribute
    {
        /// <summary>Button label. If empty, the method name is used (nicified).</summary>
        public string Name { get; }

        /// <summary>Button height in pixels. 0 = default height.</summary>
        public int Height { get; }

        public ButtonAttribute() { }
        public ButtonAttribute(string name) { Name = name; }
        public ButtonAttribute(int height) { Height = height; }
        public ButtonAttribute(string name, int height) { Name = name; Height = height; }
    }
}
