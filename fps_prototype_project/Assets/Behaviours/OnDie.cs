using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/OnDie")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "OnDie", message: "Agent Died", category: "Events", id: "ea8764068351980a295b3450791122a5")]
public sealed partial class OnDie : EventChannel { }

