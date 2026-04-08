using UnityEngine;
using System.Collections.Generic;


[System.Serializable]
public class PedidoComensal
{
    public string primerPlato;
    public string segundoPlato;
    public string postre;
    public string bebida;
    public string cafe;
}

public class OrderManager : MonoBehaviour
{

    public List<PedidoComensal> listaPedidos = new List<PedidoComensal>();

    public PedidoComensal pedidoActual;

    public void IniciarFichaComensal()
    {
        pedidoActual = new PedidoComensal();
    }

    public void GuardarFichaTerminada()
    {
        listaPedidos.Add(pedidoActual);
    }
}