using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Coun : MonoBehaviour
{
    public static Coun Instanse { get; set; }
    [SerializeField] private TMP_Text counter;
    [SerializeField] private TMP_Text Timer;
    [SerializeField] private float timer = 100f;
    private int battery = 0;

    private void Awake()
    {
        if (Instanse == null)
        {
            Instanse = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        timer -= 0.1f;
        UpdateText();
    }

    private void UpdateText()
    {
        counter.text = battery + "/15";
        Timer.text = timer.ToString();

        if (battery >= 15)
        {
            counter.text = "Unleash the Beast";
            Destroy(Timer);
        }
        if (timer <= 0)
        {
            counter.text = "У кошачки болид, у собачки, ну а ты инвалид.";
        }

    }

    public void NewBattery()
    {
        battery += 1;
        UpdateText();
    }


}