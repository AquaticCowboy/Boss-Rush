using UnityEngine;

namespace CalebGoodman
{
    public class EnergyCharger : MonoBehaviour
    {
        [SerializeField] PlayerLogic _playerLogic;
        [SerializeField] int chargeAmount = 20;
        [SerializeField] float chargeTime = 3;
        float runningChargeTime = 0;

        void Update()
        {
            runningChargeTime += Time.deltaTime;
            if (runningChargeTime >= chargeTime)
            {
                _playerLogic.ChangeEnergy(chargeAmount);
                runningChargeTime = 0;
            }
        }
    }
}
