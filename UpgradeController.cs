using UnityEngine;
using UnityEngine.UI;

public class UpgradeController : MonoBehaviour
{
    public int healthGradePrice;
    public static int healthGrade;

    public Text healthGradePriceText;
 
    private void Update()
    {
        healthGradePriceText.text = healthGradePrice.ToString();
    }

    public void OnClickUpgradeHealth()
    {
        // Check if the player has enough crystals
        if (Corn.singleton.crystals >= healthGradePrice)
        {
            // Get current number of upgrades (default 0)
            int healthGrade = PlayerPrefs.GetInt("healthGrade", 0);

            // Increase the upgrade level by 1
            healthGrade += 1;

            // Save the new health grade
            GameController.SaveHealthGrade();

            // Deduct the crystals from the player
            Corn.singleton.DecCrystals(healthGradePrice);
        }
        else
        {
            Debug.Log("Not enough crystals to upgrade health!");
        }
    }
}
