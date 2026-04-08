using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Collections;
using System.Collections.Generic; // <--- NECESARIO PARA LOS DICCIONARIOS
public class UIManager : MonoBehaviour
{
    [Header("Manager de Datos")]
    public OrderManager orderManager;

    [Header("Mis Paneles")]
    public GameObject panelComensales;
    public GameObject panelPrimerPlato;
    public GameObject panelSegundoPlato;
    public GameObject panelPostre;
    public GameObject panelBebida;
    public GameObject panelCafe;
    public GameObject panelResumen;
    public GameObject panelEstado;

    [Header("Mis Toggle Groups")]
    public ToggleGroup grupoPrimerPlato;
    public ToggleGroup grupoSegundoPlato;
    public ToggleGroup grupoPostre;
    public ToggleGroup grupoBebida;
    public ToggleGroup grupoCafe;

    [Header("Botones Siguiente (Arrástralos aquí)")]
    public Button btnContinuarInicio;
    public Button btnSigPrimerPlato;
    public Button btnSigSegundoPlato;
    public Button btnSigPostre;
    public Button btnSigBebida;
    public Button btnSigCafe;

    [Header("Textos del Panel 7 (Resumen)")]
    public TextMeshProUGUI textoTituloResumen;
    public TextMeshProUGUI textoDetalleResumen;

    [Header("Lógica de Comensales")]
    public int totalComensales = 0;
    public int comensalActual = 1;


    [Header("Referencias Pantalla 8 (Estado)")]
    public TextMeshProUGUI txtEstadoPrimero;
    public TextMeshProUGUI txtEstadoSegundo;
    public TextMeshProUGUI txtEstadoPostre;
    public Button btnRetirada;
    public TextMeshProUGUI txtBotonRetirada;
    private bool plato2Listo = false;
    private bool postreListo = false;
    private bool retiradaSolicitada = false;

    [Header("Referencias Pantalla 9 (Cuenta)")]
    public TextMeshProUGUI txtDetalleTicket;
    public GameObject panelCuenta;
    public Button btnPagarTarjeta;   // <--- ATRIBUTO AÑADIDO
    public Button btnPagarEfectivo;

    [Header("Nuevos Paneles de Pago")]
    public GameObject panelPagoTarjeta;  // Arrastra aquí el panel de tarjeta
    public GameObject panelPagoEfectivo; // Arrastra aquí el panel de efectivo
    private float totalCalculadoUltimo = 0f;
    [Header("Textos de Pago Final")]
    public TextMeshProUGUI txtTotalPagoTarjeta;  // Texto en la pantalla 10.1
    public TextMeshProUGUI txtTotalPagoTarjeta1;
    public TextMeshProUGUI txtTotalPagoTarjeta2;

    public GameObject panelPagoFinalizado;

    void Start()
    {
        btnContinuarInicio.interactable = false;
        ApagarTodosLosPaneles();
        panelComensales.SetActive(true);
    }

    void Update()
    {
        if (panelPrimerPlato.activeSelf && btnSigPrimerPlato != null)
            btnSigPrimerPlato.interactable = grupoPrimerPlato.AnyTogglesOn();

        if (panelSegundoPlato.activeSelf && btnSigSegundoPlato != null)
            btnSigSegundoPlato.interactable = grupoSegundoPlato.AnyTogglesOn();

        if (panelPostre.activeSelf && btnSigPostre != null)
            btnSigPostre.interactable = grupoPostre.AnyTogglesOn();

        if (panelBebida.activeSelf && btnSigBebida != null)
            btnSigBebida.interactable = grupoBebida.AnyTogglesOn();

        if (panelCafe.activeSelf && btnSigCafe != null)
            btnSigCafe.interactable = grupoCafe.AnyTogglesOn();
    }

    public void SeleccionarNumeroComensales(int numero)
    {
        totalComensales = numero;
        btnContinuarInicio.interactable = true;
    }

    public void IrAPrimerPlato()
    {
        if (comensalActual == 1) { orderManager.listaPedidos.Clear(); }
        orderManager.IniciarFichaComensal();

        grupoPrimerPlato.SetAllTogglesOff();
        grupoSegundoPlato.SetAllTogglesOff();
        grupoPostre.SetAllTogglesOff();
        grupoBebida.SetAllTogglesOff();
        grupoCafe.SetAllTogglesOff();

        ApagarTodosLosPaneles();
        panelPrimerPlato.SetActive(true);
    }

    public void IrASegundoPlato()
    {
        orderManager.pedidoActual.primerPlato = ObtenerTextoToggle(grupoPrimerPlato);
        ApagarTodosLosPaneles();
        panelSegundoPlato.SetActive(true);
    }

    public void IrAPostre()
    {
        orderManager.pedidoActual.segundoPlato = ObtenerTextoToggle(grupoSegundoPlato);
        ApagarTodosLosPaneles();
        panelPostre.SetActive(true);
    }

    public void IrABebida()
    {
        orderManager.pedidoActual.postre = ObtenerTextoToggle(grupoPostre);
        ApagarTodosLosPaneles();
        panelBebida.SetActive(true);
    }

    public void IrACafe()
    {
        orderManager.pedidoActual.bebida = ObtenerTextoToggle(grupoBebida);
        ApagarTodosLosPaneles();
        panelCafe.SetActive(true);
    }

    public void IrAResumen()
    {
        orderManager.pedidoActual.cafe = ObtenerTextoToggle(grupoCafe);
        ApagarTodosLosPaneles();
        panelResumen.SetActive(true);

        textoTituloResumen.text = "Resumen del pedido del comensal " + comensalActual;
        textoDetalleResumen.text =
            "• Primer plato: " + orderManager.pedidoActual.primerPlato + "\n" +
            "• Segundo plato: " + orderManager.pedidoActual.segundoPlato + "\n" +
            "• Postre: " + orderManager.pedidoActual.postre + "\n" +
            "• Bebida: " + orderManager.pedidoActual.bebida + "\n" +
            "• Café: " + orderManager.pedidoActual.cafe;
    }

    public void ConfirmarComensal()
    {
        orderManager.GuardarFichaTerminada();

        if (comensalActual < totalComensales)
        {
            comensalActual++;
            IrAPrimerPlato();
        }
        else
        {
            ApagarTodosLosPaneles();
            panelEstado.SetActive(true);
            StartCoroutine(SecuenciaEstadosPedido());
        }
    }

    private string ObtenerTextoToggle(ToggleGroup grupo)
    {
        if (grupo == null) return "Error: Grupo no asignado";
        var listaActivos = grupo.ActiveToggles();
        if (listaActivos == null) return "Error: Sin lista";

        Toggle toggleActivo = listaActivos.FirstOrDefault();

        if (toggleActivo != null)
        {
            var textoTMP = toggleActivo.GetComponentInChildren<TextMeshProUGUI>();
            if (textoTMP != null) return textoTMP.text;

            var textoLegacy = toggleActivo.GetComponentInChildren<Text>();
            if (textoLegacy != null) return textoLegacy.text;
        }

        return "Ninguna opción seleccionada";
    }

    public IEnumerator SecuenciaEstadosPedido()
    {
        // --- 1. LIMPIEZA INICIAL ---
        // Esto evita que el botón guarde órdenes de la partida anterior
        btnRetirada.onClick.RemoveAllListeners();
        btnRetirada.onClick.AddListener(ClickRetirada);

        plato2Listo = false;
        postreListo = false;
        retiradaSolicitada = false;

        // --- 2. LÓGICA DE ESTADOS ---
        txtEstadoPrimero.text = "Primer plato -> Solicitado";
        txtEstadoSegundo.text = "Segundo plato -> Solicitado";
        txtEstadoPostre.text = "Postre -> Solicitado";

        btnRetirada.interactable = false;
        txtBotonRetirada.text = "Cocinando primer plato...";

        yield return new WaitForSeconds(5f);
        txtEstadoPrimero.text = "Primer plato -> Servido";

        StartCoroutine(PrepararSiguiente("Segundo", 10f));
        txtEstadoSegundo.text = "Segundo plato -> En preparación...";

        btnRetirada.interactable = true;
        txtBotonRetirada.text = "Avisar retirada de platos";

        // Espera a que el usuario pulse para retirar el primero
        while (!retiradaSolicitada) yield return null;

        retiradaSolicitada = false; // Reset para el siguiente plato
        btnRetirada.interactable = false;
        txtBotonRetirada.text = "Esperando al chef...";

        // Espera a que el Chef termine el segundo
        while (!plato2Listo) yield return null;

        txtEstadoSegundo.text = "Segundo plato -> Servido";

        StartCoroutine(PrepararSiguiente("Postre", 10f));
        txtEstadoPostre.text = "Postre -> En preparación...";

        btnRetirada.interactable = true;
        txtBotonRetirada.text = "Avisar retirada de platos";

        // Espera a que el usuario pulse para retirar el segundo
        while (!retiradaSolicitada) yield return null;

        retiradaSolicitada = false;
        btnRetirada.interactable = false;
        txtBotonRetirada.text = "Preparando postre...";

        // Espera a que el Chef termine el postre
        while (!postreListo) yield return null;

        txtEstadoPostre.text = "Postre -> Servido";

        // --- 3. CAMBIO DE FUNCIÓN AL FINAL ---
        btnRetirada.interactable = true;
        txtBotonRetirada.text = "Solicitar Cuenta";

        // IMPORTANTE: Quitamos "ClickRetirada" y ponemos "IrACuenta"
        btnRetirada.onClick.RemoveAllListeners();
        btnRetirada.onClick.AddListener(IrACuenta);
    }
    IEnumerator PrepararSiguiente(string tipo, float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        if (tipo == "Segundo") plato2Listo = true;
        else if (tipo == "Postre") postreListo = true;
    }

    public void ClickRetirada()
    {
        retiradaSolicitada = true;
        Debug.Log("Botón pulsado: Solicitando siguiente paso.");
    }

    public void IrACuenta()
    {
        Debug.Log("SISTEMA: Generando ticket detallado por unidades.");
        ApagarTodosLosPaneles();

        if (panelCuenta != null)
        {
            panelCuenta.SetActive(true);

            if (txtDetalleTicket != null)
            {
                float totalFinal = 0;
                int numMenus = orderManager.listaPedidos.Count;
                float precioMenu = 15.00f;
                totalFinal += numMenus * precioMenu;

                // Creamos las "libretas" para contar unidades
                Dictionary<string, int> cuentaBebidas = new Dictionary<string, int>();
                Dictionary<string, int> cuentaCafes = new Dictionary<string, int>();

                // 1. RECORREMOS Y CONTAMOS
                foreach (var pedido in orderManager.listaPedidos)
                {
                    // Contar bebidas (si no es "Nada")
                    if (pedido.bebida != "No quiero bebida")
                    {
                        if (cuentaBebidas.ContainsKey(pedido.bebida)) cuentaBebidas[pedido.bebida]++;
                        else cuentaBebidas.Add(pedido.bebida, 1);
                    }

                    // Contar cafés (si no es "Nada")
                    if (pedido.cafe != "No quiero café")
                    {
                        if (cuentaCafes.ContainsKey(pedido.cafe)) cuentaCafes[pedido.cafe]++;
                        else cuentaCafes.Add(pedido.cafe, 1);
                    }
                }

                // 2. CONSTRUIMOS EL TEXTO DEL TICKET
                string textoTicket = $"Menú x{numMenus} ........................... {(numMenus * precioMenu).ToString("F2")}€\n";

                // Añadir desglose de bebidas una a una
                foreach (var item in cuentaBebidas)
                {
                    float p = ObtenerPrecioBebida(item.Key);
                    float subtotal = p * item.Value;
                    totalFinal += subtotal;
                    textoTicket += $"{item.Key} x{item.Value} ..................... {subtotal.ToString("F2")}€\n";
                }

                // Añadir desglose de cafés uno a uno
                foreach (var item in cuentaCafes)
                {
                    float p = ObtenerPrecioCafe(item.Key);
                    float subtotal = p * item.Value;
                    totalFinal += subtotal;
                    textoTicket += $"{item.Key} x{item.Value} ..................... {subtotal.ToString("F2")}€\n";
                }

                textoTicket += "_______________________________\n";
                textoTicket += $"<size=120%><b>Total ........................ {totalFinal.ToString("F2")}€</b></size>";
                totalCalculadoUltimo = totalFinal;
    txtDetalleTicket.text = textoTicket;
            }
        }
    }

    // --- TARIFA DE PRECIOS (Bebidas) ---
    float ObtenerPrecioBebida(string nombre)
    {
        switch (nombre)
        {
            case "Agua(+2€)": return 2.00f;
            case "Refresco(+3€)": return 3.00f;
            case "Vino(+4€)": return 4.00f;
            case "Cerveza(+3,5€)": return 3.50f;
            default: return 0;
        }
    }

    // --- TARIFA DE PRECIOS (Cafés) ---
    float ObtenerPrecioCafe(string nombre)
    {
        switch (nombre)
        {
            case "Café solo (+1,8€)": return 1.80f;
            case "Café con leche (+2€)": return 2.00f;
            case "Café cortado (+1,9€)": return 1.90f;
            case "Café descafeinado (+2€)": return 2.00f;
            default: return 0;
        }
    }
    // --- EL APAGADOR ÚNICO ---
    private void ApagarTodosLosPaneles()
    {
        // Esta función ahora apaga todos los paneles referenciados arriba
        if (panelComensales != null) panelComensales.SetActive(false);
        if (panelPrimerPlato != null) panelPrimerPlato.SetActive(false);
        if (panelSegundoPlato != null) panelSegundoPlato.SetActive(false);
        if (panelPostre != null) panelPostre.SetActive(false) ;
        if (panelBebida != null) panelBebida.SetActive(false);
        if (panelCafe != null) panelCafe.SetActive(false);
        if (panelResumen != null) panelResumen.SetActive(false);
        if (panelEstado != null) panelEstado.SetActive(false);
        if (panelCuenta != null) panelCuenta.SetActive(false);
        if (panelPagoTarjeta != null) panelPagoTarjeta.SetActive(false);
        if (panelPagoEfectivo != null) panelPagoEfectivo.SetActive(false);
        if (panelPagoFinalizado != null) panelPagoFinalizado.SetActive(false);
    }
    public void IrAPagoTarjeta()
    {
        Debug.Log("BOTÓN: Yendo a la pantalla de pago con tarjeta.");

        // 1. Apagamos el panel actual (y todos los demás)
        ApagarTodosLosPaneles();

        // 2. Encendemos el panel de pago con tarjeta
        if (panelPagoTarjeta != null)
        {
            panelPagoTarjeta.SetActive(true);
            if (txtTotalPagoTarjeta != null)
            {
                txtTotalPagoTarjeta.text = "Total  <b>" + totalCalculadoUltimo.ToString("F2") + "€</b>";
            }
            StartCoroutine(EsperarYFinalizarPago());
        }
    }

    // Función para el botón "Pagar en efectivo"
    public void IrAPagoEfectivo()
    {
        Debug.Log("BOTÓN: Yendo a la pantalla de pago en efectivo.");

        // 1. Apagamos el panel actual (y todos los demás)
        ApagarTodosLosPaneles();

        // 2. Encendemos el panel de pago en efectivo
        if (panelPagoEfectivo != null)
        {
            panelPagoEfectivo.SetActive(true);
            if (txtTotalPagoTarjeta1 != null)
            {
                txtTotalPagoTarjeta1.text = "Total  <b>" + totalCalculadoUltimo.ToString("F2") + "€</b>";
            }
            StartCoroutine(EsperarYFinalizarPago());
        }
    }
    IEnumerator EsperarYFinalizarPago()
    {
        // 1. Espera procesando pago
        yield return new WaitForSeconds(10.0f);

        ApagarTodosLosPaneles();
        if (panelPagoFinalizado != null)
        {
            panelPagoFinalizado.SetActive(true);
            if (txtTotalPagoTarjeta2 != null)
                txtTotalPagoTarjeta2.text = "Total pagado: <b>" + totalCalculadoUltimo.ToString("F2") + "€</b>";
        }

        // 2. Espera en pantalla de agradecimiento
        yield return new WaitForSeconds(10.0f);

        // 3. ¡REINICIO!
        ReiniciarTodoElSistema();
    }

    public void ReiniciarTodoElSistema()
    {
        // --- PASO CRÍTICO: Detener procesos pendientes ---
        StopAllCoroutines();

        // Reset de variables de cocina
        plato2Listo = false;
        postreListo = false;
        retiradaSolicitada = false;

        // Reset de datos
        comensalActual = 1;
        totalComensales = 0;
        totalCalculadoUltimo = 0f;

        if (orderManager != null) orderManager.listaPedidos.Clear();

        // Reset de UI
        ApagarTodosLosPaneles();

        // IMPORTANTE: Asegúrate de que el botón de inicio sea interactuable 
        // después de que el usuario vuelva a elegir el número de comensales.
        if (btnContinuarInicio != null) btnContinuarInicio.interactable = false;

        if (panelComensales != null)
        {
            panelComensales.SetActive(true);
        }

        // Limpieza de textos para la nueva vuelta
        if (txtEstadoPrimero != null) txtEstadoPrimero.text = "";
        if (txtEstadoSegundo != null) txtEstadoSegundo.text = "";
        if (txtEstadoPostre != null) txtEstadoPostre.text = "";

        Debug.Log("SISTEMA: Reiniciado y Corrutinas limpias.");
    }
}