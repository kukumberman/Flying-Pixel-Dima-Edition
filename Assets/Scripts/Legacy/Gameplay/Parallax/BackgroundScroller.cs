using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public bool IsPlaying = true;

    [SerializeField] private float speedMultiplier = 1;
    [SerializeField] private BackgroundLayer[] layers = null;

    private Vector3 screenBounds = Vector3.zero;

    private float coef = 0.9f;

    private CameraController cameraController = null;

    //private Vector3 cameraPreviousPosition = Vector3.zero;

    private void Start()
    {
        cameraController = FindObjectOfType<CameraController>();

        screenBounds = cameraController.GetSidePosition(1);

        for (int i = 0; i < layers.Length; i++)
        {
            CreateLayer(layers[i]);
        }
    }

    private void LateUpdate()
    {
        if (!IsPlaying)
        {
            return;
        }
        
        for (int i = 0; i < layers.Length; i++)
        {
            var layer = layers[i];

            RepositionLayer(layer);

            // use this if camera is moving (like 2d galaxy runner) - dont forget to unkomment last line

            //Vector3 difference = cameraController.transform.position - cameraPreviousPosition;
            //Vector3 translation = Vector3.Scale(difference, layer.Speed);

            // use this if camera is not moving (like 2d dino runner static player)

            Vector3 translation = Vector3.left * layer.HorizontalSpeed * speedMultiplier * Time.deltaTime;
            layer.transform.Translate(translation);
        }

        //cameraPreviousPosition = cameraController.transform.position;
    }

    private void CreateLayer(BackgroundLayer layer)
    {
        float width = layer.Width;
        int childsNeeded = Mathf.CeilToInt(screenBounds.x * 2 / width) + 1;

        var clone = Instantiate(layer);

        for (int i = 0; i < childsNeeded; i++)
        {
            float x = i * width - Mathf.CeilToInt(screenBounds.x);

            Vector3 position = layer.transform.position;
            position.x = x;

            var go = Instantiate(clone, position, Quaternion.identity, layer.transform);
            go.name = $"{layer.name} {i}";
            Destroy(go.GetComponent<BackgroundLayer>());
        }

        Destroy(clone.gameObject);

        layer.DestroyChildrens();
    }

    private void RepositionLayer(BackgroundLayer layer)
    {
        int childCount = layer.transform.childCount;

        if (childCount > 1)
        {
            var first = layer.transform.GetChild(0);
            var last = layer.transform.GetChild(childCount - 1);

            float halfWidth = last.GetComponent<SpriteRenderer>().bounds.extents.x;

            if (cameraController.GetSidePosition(1).x > last.position.x + halfWidth * coef)
            {
                first.SetAsLastSibling();
                var pos = last.position;
                pos.x += halfWidth * 2;
                first.position = pos;
            }
            else if (cameraController.GetSidePosition(-1).x < first.position.x - halfWidth * coef)
            {
                last.SetAsFirstSibling();
                var pos = first.position;
                pos.x -= halfWidth * 2;
                last.position = pos;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(screenBounds, 1f);
    }
}
