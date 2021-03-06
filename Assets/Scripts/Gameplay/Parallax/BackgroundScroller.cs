using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [SerializeField] private BackgroundLayer[] layers = null;

    private Camera cam = null;
    private Vector3 screenBounds = Vector3.zero;
    private float cameraWidth = 0;

    //private Vector3 cameraPreviousPosition = Vector3.zero;

    private void Start()
    {
        cam = Camera.main;
        screenBounds = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height));

        float height = cam.orthographicSize * 2;
        cameraWidth = height * cam.aspect;

        for (int i = 0; i < layers.Length; i++)
        {
            CreateLayer(layers[i]);
        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < layers.Length; i++)
        {
            var layer = layers[i];

            RepositionLayer(layer);

            // use this if camera is moving (like 2d galaxy runner) - dont forget to unkomment last line

            //Vector3 difference = cam.transform.position - cameraPreviousPosition;
            //Vector3 translation = Vector3.Scale(difference, layer.Speed);

            // use this if camera is not moving (like 2d dino runner static player)

            Vector3 translation = Vector3.left * layer.HorizontalSpeed * Time.deltaTime;
            layer.transform.Translate(translation);
        }

        //cameraPreviousPosition = cam.transform.position;
    }

    private void CreateLayer(BackgroundLayer layer)
    {
        float width = layer.Width;
        int childsNeeded = Mathf.CeilToInt(screenBounds.x * 2 / width) + 1;

        //GameObject parent = new GameObject("[Parent] " + layer.name);
        //parent.transform.SetParent(transform);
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
        //Transform[] childrens = layer.GetComponentsInChildren<Transform>();

        //if (childrens.Length > 1)
        int childCount = layer.transform.childCount;
        if (childCount > 1)
        {
            //Transform first = childrens[1];
            //Transform last = childrens[childrens.Length - 1];

            var first = layer.transform.GetChild(0);
            var last = layer.transform.GetChild(childCount - 1);

            float halfWidth = last.GetComponent<SpriteRenderer>().bounds.extents.x;

            var camPosition = cam.transform.position;

            float coef = 0.9f;

            //if (camPosition.x + screenBounds.x > last.position.x + halfWidth)
            if (camPosition.x + cameraWidth * 0.5 > last.position.x + halfWidth * coef)
            {
                first.SetAsLastSibling();
                var pos = last.position;
                pos.x += halfWidth * 2;
                first.position = pos;

                //first.position = new Vector3(last.position.x + halfWidth * 2, last.position.y, last.position.z);
            }
            //else if (camPosition.x - screenBounds.x < first.position.x - halfWidth)
            else if (camPosition.x - cameraWidth * 0.5 < first.position.x - halfWidth * coef)
            {
                last.SetAsFirstSibling();
                var pos = first.position;
                pos.x -= halfWidth * 2;
                last.position = pos;

                //last.position = new Vector3(first.position.x - halfWidth * 2, first.position.y, first.position.z);
            }
        }
    }
}
