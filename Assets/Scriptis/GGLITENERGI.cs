using UnityEngine;

public class GGLITENERGI : MonoBehaviour
{
    [SerializeField] private bool IsEnable = true;
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null && IsEnable)
        {
            gameObject.SetActive(false);
            PlayerMove.Instanse.SpedUP();
            Coun.Instanse.NewBattery();
        }
    }

}
