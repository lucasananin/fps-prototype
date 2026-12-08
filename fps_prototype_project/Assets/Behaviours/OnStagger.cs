using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/OnStagger")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "OnStagger", message: "Agent has been Staggered", category: "Events", id: "0dcd502f9b800f458ef75e006bb03ea6")]
public sealed partial class OnStagger : EventChannel { }

