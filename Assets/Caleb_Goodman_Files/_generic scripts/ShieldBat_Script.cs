using UnityEngine;
using UnityEngine.Events;
namespace CalebGoodman
{
    public class ShieldBat_Script : MonoBehaviour
    {
        [SerializeField] public UnityEvent shieldBreak;
        [Header("Health")]
        [SerializeField] int health = 1;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("PlayerDamage")){
                _Damage();
            }
        }


        void _Damage()
        {
            health -= 1;
            if(health <= 0) Die();
        }

        void Die()
        {
            shieldBreak.Invoke();
            Destroy(gameObject);
        }
    }
}