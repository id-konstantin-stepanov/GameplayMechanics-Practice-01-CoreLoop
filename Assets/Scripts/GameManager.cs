using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private PlayerController player;

    private int coins = 0;
    private int upgradeCost = 10;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    // ====================== TODO ======================
    public void AddCoin(int value)
    {
        
    }
}