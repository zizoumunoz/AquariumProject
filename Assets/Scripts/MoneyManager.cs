using System;
using TMPro;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [SerializeField] public long money = 0;
    [SerializeField] public long poopIncome = 1;
    [SerializeField] private long initialMoney = 100;
    public delegate void MoneyChanged(long money);
    public MoneyChanged moneyChanged;
    private bool moneyGiven = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (!moneyGiven)
        {
            if (SaveAndLoad.save != null)
            {
                AddMoney(SaveAndLoad.save.money);
                poopIncome = SaveAndLoad.save.poopIncome;
            }
            else
            {
                AddMoney(initialMoney);
            }
            moneyGiven = true;
        }
    }

    public void AddMoney(long amount)
    {
        money += amount;
        moneyChanged?.Invoke(money);
    }
    public void SpendMoney(long amount)
    {
        money -= amount;
        moneyChanged?.Invoke(money);
    }
    public void UpdateUI()
    {
        moneyChanged?.Invoke(money);
    }
}