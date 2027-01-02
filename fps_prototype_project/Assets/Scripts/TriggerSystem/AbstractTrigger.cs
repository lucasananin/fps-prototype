using lutilities.TagCollections;
using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public class AbstractTrigger : MonoBehaviour
    {
        [Header("// GENERAL")]
        [SerializeField] bool _disableOnTrigger = true;

        [Header("// TAGS")]
        [SerializeField] bool _checkForTag = true;
        [SerializeField] TagCollection _tags = null;

        [Header("// EVENTS")]
        [SerializeField] UnityEvent _onTriggerEnter = null;

        public event UnityAction OnTriggerEnterEvent = null;

        protected virtual void Awake()
        {
            var _cols = GetComponents<Collider>();

            for (int i = 0; i < _cols.Length; i++)
            {
                Collider col = _cols[i];
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_checkForTag && !_tags.CompareTag(other)) return;

            gameObject.SetActive(!_disableOnTrigger);

            _onTriggerEnter?.Invoke();
            OnTriggerEnterEvent?.Invoke();
            OnTriggerEnter_(other);
        }

        public virtual void OnTriggerEnter_(Collider other) { }
    }
}
