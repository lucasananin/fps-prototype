using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FPS
{
    public class WeaponShootPlaceholder : MonoBehaviour
    {
        //[SerializeField] WeaponBehaviour _weapon = null;
        [SerializeField] GameObject _content = null;
        [SerializeField] float _duration = 0.05f;

        private readonly List<int> _angles = new() { 45, 135, 225, 315, };

        //private void Awake()
        //{
        //    _content.SetActive(false);
        //}

        //private void OnEnable()
        //{
        //    _weapon.OnShoot += Weapon_OnShoot;
        //}

        //private void OnDisable()
        //{
        //    _weapon.OnShoot -= Weapon_OnShoot;
        //}

        private void Weapon_OnShoot()
        {
            StopAllCoroutines();
            StartCoroutine(Routine());
        }

        IEnumerator Routine()
        {
            _content.transform.localRotation = Quaternion.Euler(0f, 0f, _angles[Random.Range(0, _angles.Count)]);
            _content.SetActive(true);
            yield return new WaitForSeconds(_duration);
            _content.SetActive(false);
        }
    }
}
