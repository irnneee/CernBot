using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Std; 

public class MapaDeLuz : MonoBehaviour
{
    private ROSConnection ros;
    public string topicName = "/light_sensor";
    
    [Tooltip("El prefab de la esfera que actuará como marcador de luz")]
    public GameObject marcadorPrefab; 

    [Tooltip("Tiempo en segundos que debe pasar entre cada marcador")]
    public float tiempoEntreLecturas = 1.5f; 
    
    [Tooltip("Valor máximo del sensor de luz")]
    public float valorMaximoLuz = 1500f; 
    
    private float tiempoUltimaLectura = 0f;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.Subscribe<Float32Msg>(topicName, ProcesarLuz);
    }

    void ProcesarLuz(Float32Msg mensaje)
    {
        if (Time.time - tiempoUltimaLectura >= tiempoEntreLecturas)
        {
            tiempoUltimaLectura = Time.time;

            float intensidadLuz = mensaje.data;
            GameObject nuevoMarcador = Instantiate(marcadorPrefab, transform.position, Quaternion.identity);
            Renderer rend = nuevoMarcador.GetComponent<Renderer>();
            
            if (rend != null)
            {
                // Normalizamos el valor del sensor de 0 a 1
                float intensidadNormalizada = intensidadLuz / valorMaximoLuz;
                intensidadNormalizada = Mathf.Clamp01(intensidadNormalizada);

                // --- MAGIA DEL ARCOÍRIS (HSV) ---
                // En HSV: 0.66f es Azul oscuro, 0.0f es Rojo intenso.
                // Interpolamos el Tono (Hue) para que vaya del azul al rojo pasando por cian, verde y amarillo.
                float tono = Mathf.Lerp(0.66f, 0.0f, intensidadNormalizada);
                Debug.Log("Intensidad: " + intensidadLuz + " -> Tono HSV: " + tono);

                // Convertimos ese Tono a un color real. 
                // Los dos '1f' son para mantener la Saturación y el Brillo al máximo y que los colores sean vivos.
                rend.material.color = Color.HSVToRGB(tono, 1f, 1f);
            }
        }
    }
}