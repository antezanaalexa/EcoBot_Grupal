using UnityEngine;

public enum NivelDificultad { Facil = 0, Normal = 1, Dificil = 2 }

// Guarda el nivel elegido en el menú y entrega los valores de cada nivel.
// Es estático: cualquier script puede leerlo con Dificultad.Vidas, Dificultad.Tiempo, etc.
// Para cambiar el balance del juego, solo edita los números dentro de Elegir(fácil, normal, difícil).
public static class Dificultad
{
    const string clave = "EcoBotDificultad";

    public static NivelDificultad Actual
    {
        get { return (NivelDificultad)Mathf.Clamp(PlayerPrefs.GetInt(clave, 1), 0, 2); }
        set { PlayerPrefs.SetInt(clave, (int)value); PlayerPrefs.Save(); }
    }

    static T ElegirDe<T>(NivelDificultad nivel, T facil, T normal, T dificil)
    {
        switch (nivel)
        {
            case NivelDificultad.Facil: return facil;
            case NivelDificultad.Dificil: return dificil;
            default: return normal;
        }
    }
    static T Elegir<T>(T facil, T normal, T dificil) { return ElegirDe(Actual, facil, normal, dificil); }

    // Nombre y color de cualquier nivel (el menú los usa para dibujar los 3 botones).
    public static string NombreDe(NivelDificultad n) { return ElegirDe(n, "FÁCIL", "NORMAL", "DIFÍCIL"); }
    public static Color ColorDe(NivelDificultad n) { return ElegirDe(n, new Color(.16f, .62f, .42f), new Color(.2f, .48f, .8f), new Color(.82f, .25f, .25f)); }
    public static string Nombre { get { return NombreDe(Actual); } }
    public static Color ColorNivel { get { return ColorDe(Actual); } }

    // ---------- Jugador ----------
    public static int Vidas { get { return Elegir(5, 4, 3); } }
    public static float Tiempo { get { return Elegir(360f, 330f, 300f); } }          // segundos
    public static int LimiteMochila { get { return Elegir(4, 3, 3); } }
    public static int Penalizacion { get { return Elegir(10, 20, 40); } }            // puntos que se pierden al fallar el tacho
    public static float TiempoEntreDanos { get { return Elegir(3f, 2f, 1.5f); } }    // segundos de protección tras recibir daño
    public static int BonusPorSegundo { get { return Elegir(1, 2, 3); } }            // puntos extra por cada segundo que sobre al ganar

    // ---------- Mapa y basura ----------
    // Se quedan solo los residuos más cercanos al inicio, así el mapa "se hace más pequeño" en los niveles bajos.
    // Difícil usa todos los residuos de la escena (int.MaxValue).
    public static int Residuos { get { return Elegir(10, 16, int.MaxValue); } }
    public static int Manchas { get { return Elegir(1, 3, 5); } }                    // derrames peligrosos
    public static float TamanoMancha { get { return Elegir(1.3f, 1.6f, 1.9f); } }
    public static bool ManchasSeMueven { get { return Actual == NivelDificultad.Dificil; } }

    // ---------- Zombis de basura ----------
    public static int Zombis { get { return Elegir(1, 3, 5); } }
    public static float VelocidadZombi { get { return Elegir(2.5f, 3.5f, 4.5f); } }  // el jugador camina a 6 y corre a 10
    public static float RangoZombi { get { return Elegir(6f, 8f, 11f); } }           // a qué distancia te detectan

    public static string Resumen
    {
        get
        {
            int seg = Mathf.RoundToInt(Tiempo);
            string reloj = (seg / 60) + ":" + (seg % 60).ToString("00");
            string res = Residuos == int.MaxValue ? "todos los residuos" : Residuos + " residuos";
            string zom = Zombis == 1 ? "1 zombi" : Zombis + " zombis";
            return Vidas + " vidas · " + reloj + " · " + res + " · " + zom;
        }
    }

    // Récord de puntos (solo partidas ganadas), uno por cada nivel.
    public static int Record { get { return PlayerPrefs.GetInt(clave + "Record" + (int)Actual, 0); } }
    public static bool RegistrarPuntos(int puntos)
    {
        if (puntos <= Record) return false;
        PlayerPrefs.SetInt(clave + "Record" + (int)Actual, puntos);
        PlayerPrefs.Save();
        return true;
    }
}
