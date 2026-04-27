using UnityEngine;
using UnityEngine.UI;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Sensor; 

public class SuscriptorCamaras : MonoBehaviour
{
    private ROSConnection ros;
    
    [Header("Cámara 1 (Izquierda)")]
    public string topicCamara1 = "/image_raw/compressed";
    public RawImage pantallaCamara1;
    public AspectRatioFitter ajustadorProporcion1;
    private Texture2D texturaCamara1;

    [Header("Cámara 2 (Derecha)")]
    public string topicCamara2 = "/image_raw/compressed2";
    public RawImage pantallaCamara2;
    public AspectRatioFitter ajustadorProporcion2;
    private Texture2D texturaCamara2;

    void Start()
    {
        // Inicializamos las dos texturas por separado
        texturaCamara1 = new Texture2D(1, 1);
        texturaCamara2 = new Texture2D(1, 1);
        
        ros = ROSConnection.GetOrCreateInstance();
        
        // Nos suscribimos a ambos tópicos dirigiendo cada uno a su propia función
        ros.Subscribe<CompressedImageMsg>(topicCamara1, ProcesarImagen1);
        ros.Subscribe<CompressedImageMsg>(topicCamara2, ProcesarImagen2);
    }

    // --- PROCESADO CÁMARA 1 ---
    void ProcesarImagen1(CompressedImageMsg mensaje)
    {
        texturaCamara1.LoadImage(mensaje.data);
        pantallaCamara1.texture = texturaCamara1;

        if (ajustadorProporcion1 != null)
        {
            float proporcionReal = (float)texturaCamara1.width / texturaCamara1.height;
            ajustadorProporcion1.aspectRatio = proporcionReal;
        }
    }

    // --- PROCESADO CÁMARA 2 ---
    void ProcesarImagen2(CompressedImageMsg mensaje)
    {
        texturaCamara2.LoadImage(mensaje.data);
        pantallaCamara2.texture = texturaCamara2;

        if (ajustadorProporcion2 != null)
        {
            float proporcionReal = (float)texturaCamara2.width / texturaCamara2.height;
            ajustadorProporcion2.aspectRatio = proporcionReal;
        }
    }
}