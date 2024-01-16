using UnityEngine;

public class Collectible : MonoBehaviour
{
    const string PLAYER_TAG_NAME = "Player";

    private void OnCollisionEnter(Collision collision)
    {
        const string methodName = "OnCollisionEnter()";
        Debug.Log($"{methodName}:: {collision.gameObject.name} collided with {gameObject.name}");
        if (collision != null && collision.gameObject != null && collision.gameObject.tag.Equals(PLAYER_TAG_NAME))
        {
            // do something
            Debug.Log($"{methodName}:: Invoking scenemanager here to move to next level.");
            // get the scene object
            GameObject levelGameObject = GameObject.FindGameObjectWithTag("Level");
            if (levelGameObject != null)
            {
                ScenarioManager scenarioManager = levelGameObject.transform.GetComponent<ScenarioManager>();
                if (scenarioManager != null)
                {
                    Debug.Log($"{methodName}:: calling to Remove {gameObject.name} using DeleteGameObject() method of Scenario Manager");
                    // remove element ..
                    scenarioManager.DeleteGameObject(gameObject.name);
                }
            }
        }
    }
}
