using UnityEngine;

namespace lutilities.General
{
    public class SetParentOnAwake : MonoBehaviour
    {
        [SerializeField] Transform _parent = null;

        private void Awake()
        {
            transform.SetParent(_parent);
        }
    }
}
