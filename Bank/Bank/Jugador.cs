using System;

public class Jugador
{
    private string nombre;
    private int vida;
    private double oro;
    private bool npc;
    private int resistencia;

    // Constructor por defecto
    public Jugador() { }

    // Constructor con nombre
    public Jugador(string nombre)
    {
        if (nombre == null) throw new NullReferenceException(); // Esto para el test 10
        this.nombre = nombre;
        this.vida = 100;
        this.oro = 0;
        this.npc = false;
        this.resistencia = 50;
    }

    // Getters (necesarios para los tests)
    public int GetVida() => vida;
    public void QuitarVida(int cantidad)
    {
        vida -= cantidad;
    }
    public string GetNombre() => nombre;
    public double GetOro() => oro;
    public bool IsNpc() => npc;
    public int GetResistencia() => resistencia;

    public void CambiarNombre(string nuevoNombre)
    {
        if (nuevoNombre == null) throw new System.NullReferenceException();
        this.nombre = nuevoNombre;
    }

    public void AnyadirOro(int cantidad) => oro += cantidad;

    public void QuitarOro(int cantidad)
    {
        if (cantidad > oro) throw new System.ArgumentOutOfRangeException();
        oro -= cantidad;
    }

    public void AsignarNPC() => npc = true;
    public void DesasignarNPC() => npc = false;

    public void AnyadirResistencia()
    {
        if (npc) throw new System.Exception("Error de resistencia, este personaje es un npc");
        resistencia += 10;
    }

    public void QuitarResistencia()
    {
        if (resistencia <= 0) throw new System.ArgumentOutOfRangeException();
        resistencia -= 10;
    }
}