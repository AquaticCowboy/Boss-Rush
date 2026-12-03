using Unity.VisualScripting;
using UnityEngine;

public class Parry_Script : MonoBehaviour
{
    [SerializeField] GameObject ParentBullet;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("PlayerDamage"))
        {
            Destroy(ParentBullet);
        }
    }
}
