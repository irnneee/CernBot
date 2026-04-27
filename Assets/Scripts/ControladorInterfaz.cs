using UnityEngine;

public class ControladorInterfaz : MonoBehaviour
{
    [Tooltip("Arrastra aquí el Panel 'Contenedor Camaras' que agrupa todo")]
    public GameObject contenedorPrincipal;

    public void AlternarSistemaVision()
    {
        // Lee el estado del contenedor principal y lo invierte
        contenedorPrincipal.SetActive(!contenedorPrincipal.activeSelf);
    }
}