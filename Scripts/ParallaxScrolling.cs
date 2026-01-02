using UnityEngine;
using System.Collections;
public class ParallaxScrolling : MonoBehaviour
 {
    // public float parallaxEffectMultiplier;
    // private Transform cameraTransform;
    // private Vector3 lastCameraPosition;
    // private float textureUnitSizeX;

    // void Start()
    // {
    //     cameraTransform = Camera.main.transform;
    //     lastCameraPosition = cameraTransform.position;
    //     Sprite sprite = GetComponent<SpriteRenderer>().sprite;
    //     Texture2D texture = sprite.texture;
    //     textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
    // }

    // void LateUpdate()
    // {
    //     Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
    //     transform.position += new Vector3(deltaMovement.x * parallaxEffectMultiplier, 0, 0);
    //     lastCameraPosition = cameraTransform.position;

    //     if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= textureUnitSizeX)
    //     {
    //         float offsetPositionX = (cameraTransform.position.x - transform.position.x) % textureUnitSizeX;
    //         transform.position = new Vector3(cameraTransform.position.x + offsetPositionX, transform.position.y, transform.position.z);
    //     }
    // }
    

    public Transform cameraTransform ;
    public float parallaxFactor = 0.5f;
    private Vector3 previousCameraPosition;
    private Vector3 deltaCameraPosition;
    void Start()
    {
        previousCameraPosition = cameraTransform.position;
    }

    void Update()
    {
        deltaCameraPosition = cameraTransform.position - previousCameraPosition;
        Vector3 parallaxPosition =  new Vector3(transform.position.x+ (deltaCameraPosition.x * parallaxFactor), transform.position.y ,transform.position.z);
        transform.position = parallaxPosition;
        previousCameraPosition = cameraTransform.position;
    }
}
