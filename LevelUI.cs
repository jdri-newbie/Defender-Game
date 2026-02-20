using UnityEngine;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    public Text levelText;

    private void Update()
    {
        levelText.text = LevelController.level.ToString();
    }
}
