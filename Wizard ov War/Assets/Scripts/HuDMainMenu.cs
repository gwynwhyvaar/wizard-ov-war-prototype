using TMPro;

using UnityEngine;

public class HuDMainMenu : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _levelNameText;
    [SerializeField] TextMeshProUGUI _levelObjectiveText;

    private void Awake() => SetHudTexts();

    void SetHudTexts()
    {
        GameObject levelGameObject = GameObject.FindGameObjectWithTag("Level");
        if (levelGameObject != null)
        {
            ScenarioManager scenarioManager = levelGameObject.transform.GetComponent<ScenarioManager>();
            if (scenarioManager != null)
            {
                // set the HUD texts
                _levelNameText.text = _levelNameText.text.Replace("%levelName%", scenarioManager.GetLevelName());
                _levelObjectiveText.text = _levelObjectiveText.text.Replace("%objective%", scenarioManager.GetLevelObjective());
            }
        }
    }
}
