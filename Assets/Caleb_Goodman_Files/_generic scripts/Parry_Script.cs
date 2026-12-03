using Unity.VisualScripting;
using UnityEngine;
namespace CalebGoodman
{
    public class Parry_Script : MonoBehaviour
    {
        [SerializeField] GameObject ParentBullet;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("PlayerDamage"))
            {
                Destroy(ParentBullet);
            }
        }
    }
}