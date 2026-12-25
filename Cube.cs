using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;
    private Material cubeMaterial;

    /* Previous Challenge: Random RGB Color
    Replaced by the smooth color transition system.

    [SerializeField]private float cubeRed;
    [SerializeField]private float cubeGreen;
    [SerializeField]private float cubeBlue;
    

    // Configurable Random Range
    private float minColor = 0.0f;
    private float maxColor = 1.0f;
    
    
    */
    private const float cubeOpacity = 0.7f;

    private Color startColor;
    private Color endColor;

    public Color[] colors;
    private int colorIndex = 0;

    private float colorProgress = 0.0f;
    private float colorDuration = 5.0f;

    

    // Cube Rotation Speed Management
    private float rotationSpeed;

    //  Configurable Random Speed
    private float minRotationSpeed = 20;
    private float maxRotationSpeed = 200;

    // Configurable Random Scale
    private float minScale = 0.5f;
    private float maxScale = 3.0f;



    void Start()
    {
        float randomX = Random.Range(-5.0f , 5.0f);
        float randomY = Random.Range(0.0f , 5.0f);
        float randomZ = Random.Range(-5.0f, 5.0f);
        transform.position = new Vector3(randomX, randomY, randomZ);
        transform.localScale = Vector3.one * Random.Range(minScale, maxScale);

        rotationSpeed = Random.Range(minRotationSpeed, maxRotationSpeed);
        cubeMaterial = Renderer.material;

        /* Previous Challenge: Generate a random color at startup.

        cubeRed = Random.Range(minColor, maxColor);
        cubeGreen = Random.Range(minColor, maxColor);
        cubeBlue = Random.Range(minColor, maxColor);
        cubeMaterial.color = new Color(cubeRed, cubeGreen, cubeBlue , cubeOpacity);*/

        startColor = colors[colorIndex];
        endColor = colors[colorIndex + 1];
       
    }
    
    void Update()
    {
        transform.Rotate(0.0f, rotationSpeed * Time.deltaTime, 0.0f);

        ColorChange();
    }

    private void ColorChange()
    {
        colorProgress +=  Time.deltaTime/colorDuration;
       Color currentColor = Color.Lerp(startColor, endColor, colorProgress);
        currentColor.a = cubeOpacity;
        cubeMaterial.color = currentColor;

        // Reset Color Progress
        if(colorProgress >= 1)
        {
            colorProgress = 0.0f;
            colorIndex++;
            if(colorIndex >= colors.Length)
            {
                colorIndex = 0;
            }
            startColor = endColor;

            int nextColorIndex = colorIndex + 1;
            if (nextColorIndex  >= colors.Length)
            {
                nextColorIndex = 0;
            }
            endColor = colors[nextColorIndex];
        }
    }
}
