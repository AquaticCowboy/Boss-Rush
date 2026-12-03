using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

namespace CalebGoodman
{
    public class Golem_Script : MonoBehaviour
    {
        Animator _anim;
        [Header("Health")]
        public int maxHealth = 2;
        int currentHealth;

        [Header("Targetting Properties")]
        [SerializeField] NavMeshAgent _agent;
        public GameObject _player;
        public float targetInterval = 0.1f; 
        float targetTimer = 0;

        [Header("Attack Properties")]
        [SerializeField] GameObject AttackBox;
        public float attackRange = 3.0f;

        [Header("Bools")]
        bool inAction = false;
        private void Awake()
        {
            _player = GameObject.FindWithTag("Player");
            currentHealth = maxHealth;
            _anim = GetComponent<Animator>();
            
        }

        private void Update()
        {
            if (!inAction)
            {
                targetTimer += Time.deltaTime;
                if (targetTimer >= targetInterval) _agent.destination = _player.transform.position;
            }
            CheckAttack();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("PlayerDamage"))
            {
                currentHealth--;
                if (currentHealth <= 0) Destroy(gameObject); 
            }
        }

        public void CheckAttack()
        {
            if (inAction) return;
            float _distance = Vector3.Distance(transform.position, _player.transform.position);

            Vector3 toPlayer = (_player.transform.position - transform.position).normalized;
            float dot = Vector3.Dot(transform.forward, toPlayer);
            Debug.Log("CheckAttack");
            if(_distance <= attackRange && dot >= 0.45)
            {
                
                _anim.SetTrigger("Attacking");
            }
        }

        public void Attack()
        {
            inAction = true;
            AttackBox.SetActive(true);
            _agent.enabled = false;

        }

        public void FinishAttack()
        {
            inAction = false;
            AttackBox.SetActive(false);
            
            _agent.enabled = true;
        }
    }
}
