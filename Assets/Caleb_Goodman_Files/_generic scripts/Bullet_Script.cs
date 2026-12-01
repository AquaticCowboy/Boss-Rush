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
            Debug.Log(other.name);
            if (other.tag == "Player") DestroyBullet();
        }

        public void DestroyBullet()
        {
            Destroy(gameObject);
        }
    }
}
