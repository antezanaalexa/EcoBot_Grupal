using UnityEngine;
// Sonidos breves sintetizados: no requieren archivos externos.
public class EcoBotAudio : MonoBehaviour
{
    static EcoBotAudio instancia;
    AudioSource fuente;
    public static float Volumen { get { return PlayerPrefs.GetFloat("EcoBotVolumen",.5f); } }
    public static void Preparar()
    {
        if(instancia!=null) return;
        var objeto=new GameObject("EcoBot Audio"); instancia=objeto.AddComponent<EcoBotAudio>();
        instancia.fuente=objeto.AddComponent<AudioSource>(); DontDestroyOnLoad(objeto);
    }
    public static void AjustarVolumen(float volumen)
    { PlayerPrefs.SetFloat("EcoBotVolumen",volumen); PlayerPrefs.Save(); }
    public static void Sonar(float frecuencia)
    {
        Preparar(); const int muestras=4800; float[] datos=new float[muestras];
        for(int i=0;i<muestras;i++) datos[i]=Mathf.Sin(2*Mathf.PI*frecuencia*i/24000f)*.18f*(1-i/(float)muestras);
        AudioClip clip=AudioClip.Create("Aviso",muestras,1,24000,false); clip.SetData(datos,0);
        instancia.fuente.PlayOneShot(clip,Volumen); Destroy(clip,1f);
    }
}
