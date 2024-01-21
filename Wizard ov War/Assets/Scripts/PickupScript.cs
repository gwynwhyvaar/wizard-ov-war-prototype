using UnityEngine;

public class PickupScript : MonoBehaviour
{
    [SerializeField] float _healthPickupPoint = 100.0f;
    [SerializeField] bool _isPickupOnly;

    const string PLAYER_TAG_NAME = "Player";

    private void OnCollisionEnter(Collision collision)
    {
        const string methodName = "OnCollisionEnter()";
        Debug.Log($"{methodName}:: {collision.gameObject.name} collided with {gameObject.name}");
        if (collision != null && collision.gameObject != null && collision.gameObject.tag.Equals(PLAYER_TAG_NAME))
        {
            // do something
            Debug.Log($"{methodName}:: Adding to the Player's current life point.");
            GameObjectHealth gameObjectHealth = collision.transform.GetComponent<GameObjectHealth>();
            if (gameObjectHealth != null)
            {
                if (_isPickupOnly)
                {
                    gameObjectHealth.AddLifePoint(_healthPickupPoint);
                }
                // destroy item (i.e. pick it up)
                Destroy(gameObject);
            }
            else
            {
                Debug.Log($"Enemy Health Script is missing from the enemy with tag {collision.gameObject.tag}");
            }
        }
    }
}
