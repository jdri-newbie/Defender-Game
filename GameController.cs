using UnityEngine;

public class GameController : MonoBehaviour
{
    public static void SaveLevel()
    {
        PlayerPrefs.SetInt("level", LevelController.level);
    }

     // Save the number of crystals
    public static void SaveCrystals()
    {
        PlayerPrefs.SetInt("crystals", Corn.singleton.crystals);
    }

    public static void SaveHealthGrade()
    {
        int healthGrade = PlayerPrefs.GetInt("healthGrade", 0);
        PlayerPrefs.SetInt("healthGrade", healthGrade);
        PlayerPrefs.Save(); // optional: ensures immediate write
    }

     public void ClearSave()
    {
        ClearLevel();
        ClearCrystals();
        ClearHealthGrade(); 
    }

    public static void ClearLevel()
    {
        PlayerPrefs.SetInt("level", 1);
    }

     // Reset crystals to 0
    public static void ClearCrystals()
    {
        PlayerPrefs.SetInt("crystals", 0);
    }

    public static void ClearHealthGrade()
    {
        PlayerPrefs.SetInt("healthGrade", 0);
        PlayerPrefs.Save(); // optional: ensures immediate write
    }
}
