using UnityEngine;
using CalebGoodman;
using UnityEditor.Experimental.GraphView;

namespace CalebGoodman
{
    public class Bullet_Script : MonoBehaviour
    {
        Rigidbody RB;

        [Header("Bullet Properties")]
        public float bulletSpeed = 1;

        private void Start()
        {
            RB = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            RB.linearVelocity = transform.forward * bulletSpeed;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Player") Destroy(gameObject);
        }
    }
}
