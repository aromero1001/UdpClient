using System.Net;
using System.Net.Sockets;
using System.Text;

// --- CONFIGURACIÓN ---
int puerto = 11000;
string ipLocal = "127.0.0.1";

// --- 1. EL RECEPTOR (Escucha mensajes) ---
var receptorTask = Task.Run(() =>
{
    // Escucha en el puerto 11000
    using UdpClient receptor = new UdpClient(puerto);
    Console.WriteLine("[Receptor] Esperando datagrama UDP...");

    // IPEndPoint.Any permite recibir de cualquier IP que mande al puerto 11000
    IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

    // Receive es bloqueante (espera hasta que llega algo)
    byte[] bytesRecibidos = receptor.Receive(ref remoteEP);
    string mensaje = Encoding.UTF8.GetString(bytesRecibidos);

    Console.WriteLine($"[Receptor] ¡Llegó algo desde {remoteEP}!");
    Console.WriteLine($"[Receptor] Mensaje: {mensaje}");
});

// --- 2. EL EMISOR (Envía mensajes) ---
await Task.Delay(500); // Pausa para asegurar que el receptor esté listo

using UdpClient emisor = new UdpClient();
byte[] data = Encoding.UTF8.GetBytes("¡Hola! Soy un paquete UDP veloz.");

Console.WriteLine("[Emisor] Enviando paquete...");
// En UDP enviamos directamente a la IP y Puerto en un solo paso
await emisor.SendAsync(data, data.Length, ipLocal, puerto);

// Esperar a que el receptor termine
await receptorTask;
Console.WriteLine("--- Fin de la comunicación UDP ---");