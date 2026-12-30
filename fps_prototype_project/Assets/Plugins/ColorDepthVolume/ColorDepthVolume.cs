using System;
using UnityEngine.Rendering;

[Serializable, VolumeComponentMenu("Custom/Color Depth")]
public class ColorDepthVolume : VolumeComponent
{
    public ClampedIntParameter redBits = new(8, 1, 8);
    public ClampedIntParameter greenBits = new(8, 1, 8);
    public ClampedIntParameter blueBits = new(8, 1, 8);
    public ClampedFloatParameter dither = new(0f, 0f, 1f);

    public bool IsActive() =>
        redBits.value < 8 || greenBits.value < 8 || blueBits.value < 8;
}
