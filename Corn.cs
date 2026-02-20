using UnityEngine;

public class Corn : MonoBehaviour
{
    public static Corn singleton;
    public int health;
    public int crystals;
    public int initHealth;         // initial health level
    public int healthPerUpgrade;   // amount health increases per upgrade
 
    private void Awake()
    {
        singleton = this;
         
        crystals = PlayerPrefs.GetInt("crystals", 0); // Load saved crystals, default to 0 if no save exists
        int healthBonus = healthPerUpgrade * PlayerPrefs.GetInt("healthGrade", 0);
        health = initHealth + healthBonus;
    }

     public void TakeDamage()
    {
        if(health > 0)
        {
            health -= 1;
        }
    }

    public void AddCrystals(int newCrystals)
    {
        crystals += newCrystals;
        GameController.SaveCrystals(); // save after updating
    }

    public void DecCrystals(int spentCrystals)
    {
        crystals -= spentCrystals;
        GameController.SaveCrystals(); // save immediately after reducing
    }
}

