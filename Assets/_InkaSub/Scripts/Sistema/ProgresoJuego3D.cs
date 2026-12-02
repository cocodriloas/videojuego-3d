using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Guarda la partida EN DISCO (PlayerPrefs) cada vez que activas un cangrejo, así se puede
// cerrar el juego y seguir otro día desde el menú con "Continuar" (como ProgresoJuego del 2D,
// que solo duraba mientras el juego estaba abierto).
// Lo que se guarda: el cangrejo, las bacterias y habilidades, con qué animales ya hablaste,
// qué salas de oleadas ya despejaste y qué enemigos ya vencidos no deben volver.
// Lo restaura RestaurarProgreso3D al empezar el nivel.
public static class ProgresoJuego3D
{
    const string Clave = "inkasub_partida";

    [System.Serializable]
    public class Datos
    {
        public string puntoControl;        // nombre del cangrejo, por ejemplo "Cangrejo_2 (punto de control)"
        public int bacterias;
        public bool dash, dobleDisparo;
        public List<string> bacteriasRecogidas = new List<string>();
        public List<string> npcsHablados = new List<string>();
        public List<string> oleadasTerminadas = new List<string>();
        public List<string> enemigosVencidos = new List<string>();
        public string fecha;
    }

    // Lo que pasó en ESTA partida desde que se cargó el nivel (se suma a lo guardado)
    static readonly HashSet<string> bacteriasSesion = new HashSet<string>();
    static readonly HashSet<string> enemigosSesion = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Iniciar()
    {
        bacteriasSesion.Clear();
        enemigosSesion.Clear();
        SceneManager.sceneLoaded += (escena, modo) => { bacteriasSesion.Clear(); enemigosSesion.Clear(); };
    }

    public static bool HayPartida => PlayerPrefs.HasKey(Clave);

    public static Datos Cargar()
    {
        if (!HayPartida) return null;
        try { return JsonUtility.FromJson<Datos>(PlayerPrefs.GetString(Clave)); }
        catch { return null; }   // partida dañada: se empieza de cero
    }

    public static void Borrar()
    {
        PlayerPrefs.DeleteKey(Clave);
        PlayerPrefs.Save();
        bacteriasSesion.Clear();
        enemigosSesion.Clear();
    }

    // Identificador estable de un objeto del nivel: su nombre y dónde estaba al empezar
    // (el nivel se arma siempre igual, así que coincide entre partidas)
    public static string Id(string nombre, Vector3 posicionInicial)
    {
        return nombre + "@" + Mathf.RoundToInt(posicionInicial.x * 10f) + "," + Mathf.RoundToInt(posicionInicial.y * 10f) + "," + Mathf.RoundToInt(posicionInicial.z * 10f);
    }

    public static void BacteriaRecogida(string id) { bacteriasSesion.Add(id); }
    public static void EnemigoVencido(string id) { enemigosSesion.Add(id); }

    // RestaurarProgreso3D: lo guardado vuelve a contar como "ya hecho" en esta partida
    public static void Sembrar(Datos d)
    {
        bacteriasSesion.UnionWith(d.bacteriasRecogidas);
        enemigosSesion.UnionWith(d.enemigosVencidos);
    }

    // Lo llama el cangrejo al activarse
    public static void Guardar(PuntoControl3D punto)
    {
        Datos d = new Datos();
        d.puntoControl = punto.name;
        d.bacterias = Recolectable3D.BacteriasRecogidas;
        if (SubmarinoSalud3D.instancia != null)
        {
            SubmarinoMovimiento3D mov = SubmarinoSalud3D.instancia.GetComponent<SubmarinoMovimiento3D>();
            SubmarinoDisparo3D disp = SubmarinoSalud3D.instancia.GetComponent<SubmarinoDisparo3D>();
            d.dash = mov != null && mov.dashDesbloqueado;
            d.dobleDisparo = disp != null && disp.habilidadDesbloqueada;
        }
        d.bacteriasRecogidas.AddRange(bacteriasSesion);
        d.enemigosVencidos.AddRange(enemigosSesion);
        foreach (NPCDialogo3D npc in Object.FindObjectsByType<NPCDialogo3D>(FindObjectsSortMode.None))
            if (npc.YaHablo) d.npcsHablados.Add(npc.nombreNPC);
        foreach (GeneradorOleadas3D g in Object.FindObjectsByType<GeneradorOleadas3D>(FindObjectsSortMode.None))
            if (g.Terminado) d.oleadasTerminadas.Add(g.Id);
        d.fecha = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        PlayerPrefs.SetString(Clave, JsonUtility.ToJson(d));
        PlayerPrefs.Save();
    }

    // Texto corto para el botón "Continuar" del menú, por ejemplo "Cangrejo 2 · Bacterias 3"
    public static string Resumen()
    {
        Datos d = Cargar();
        if (d == null) return "";
        string cangrejo = d.puntoControl;
        int guion = cangrejo.IndexOf('_');
        if (guion >= 0 && guion + 1 < cangrejo.Length) cangrejo = "Cangrejo " + cangrejo[guion + 1];
        return cangrejo + "  ·  Bacterias " + d.bacterias + "  ·  " + d.fecha;
    }
}
