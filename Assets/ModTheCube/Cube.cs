using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;
    private Material material;
    private float xRotationSpeed;
    private float yRotationSpeed;
    private float zRotationSpeed;
    
    void Start()
    {
        xRotationSpeed = Random.Range(-50.0f, 50.0f);
        yRotationSpeed = Random.Range(-50.0f, 50.0f);
        zRotationSpeed = Random.Range(-50.0f, 50.0f);
        transform.localScale = Vector3.one * 1.3f;

        material = Renderer.material;
        
        InvokeRepeating("changeLocation", Random.Range(0.1f,5.0f), Random.Range(1.0f, 5.0f));
        InvokeRepeating("changeRotationSpeeds", Random.Range(0.1f,5.0f), Random.Range(1.0f, 5.0f));
        InvokeRepeating("changeScale", Random.Range(0.1f,5.0f), Random.Range(1.0f, 5.0f));
        InvokeRepeating("changeColor", Random.Range(0.1f,5.0f), Random.Range(1.0f, 5.0f));
    }
    
    void Update()
    {
        transform.Rotate(xRotationSpeed * Time.deltaTime, yRotationSpeed * Time.deltaTime, zRotationSpeed * Time.deltaTime);
    }

    private void changeLocation()
    {
        float x = Random.Range(-10.0f, 10.0f);
        float y = Random.Range(-5.0f, 5.0f);
        float z = Random.Range(-10.0f, 10.0f);
        transform.position = new Vector3(x, y, z);
    }
    private void changeRotationSpeeds()
    {
        xRotationSpeed = Random.Range(-50.0f, 50.0f);
        yRotationSpeed = Random.Range(-50.0f, 50.0f);
        zRotationSpeed = Random.Range(-50.0f, 50.0f);
    }
    private void changeScale()
    {
        float scale = Random.Range(0.5f, 3.0f);
        transform.localScale = Vector3.one * scale;
    }
    private void changeColor()
    {
        float r = Random.Range(0.0f, 1.0f);
        float g = Random.Range(0.0f, 1.0f);
        float b = Random.Range(0.0f, 1.0f);
        float a = Random.Range(0.5f, 1.0f);
        material.color = new Color(r, g, b, a);
    }

}
