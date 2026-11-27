using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace TRABAJO_P
{
    public partial class FrmGestionExpedientes : Form
    {
        private static FrmGestionExpedientes instancia = null;
        public static FrmGestionExpedientes ventana_unica()
        {
            if (instancia == null)
            {
                instancia = new FrmGestionExpedientes();
                return instancia;
            }
            return instancia;
        }
        public static string[] codigo = new string[50];
        public static string[] remitente = new string[50];
        public static string[] asunto = new string[50];
        public static string[] tipodedocumento = new string[50];
        public static string[] numerodeldocumento = new string[50];
        public static string[] fechas = new string[50];
        public static string[] estados = new string[50];
        public static int cantidad = 0;
        private static readonly string carpetaDatos = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TrabajoP");
        private static readonly string archivoDatos = Path.Combine(carpetaDatos, "expedientes.txt");
        private static readonly string archivoDatosJsonAnterior = Path.Combine(carpetaDatos, "expedientes.json");
        static FrmGestionExpedientes()
        {
            CargarExpedientes();
        }
        private static void CargarExpedientes()
        {
            try
            {
                if (File.Exists(archivoDatos))
                {
                    var lineas = File.ReadAllLines(archivoDatos, Encoding.UTF8);
                    cantidad = Math.Min(Math.Max(lineas.Length - 1, 0), codigo.Length);
                    for (int i = 0; i < cantidad; i++)
                    {
                        var campos = ParsearLinea(lineas[i + 1]);
                        if (campos.Length != 7)
                            throw new FormatException($"La línea {i + 2} no contiene los 7 campos esperados.");

                        codigo[i] = campos[0];
                        remitente[i] = campos[1];
                        asunto[i] = campos[2];
                        tipodedocumento[i] = campos[3];
                        numerodeldocumento[i] = campos[4];
                        fechas[i] = campos[5];
                        estados[i] = campos[6];
                    }
                    return;
                }
                if (File.Exists(archivoDatosJsonAnterior))
                    CargarJsonAnterior();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los expedientes: " + ex.Message,
                    "Error de lectura", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static void CargarJsonAnterior()
        {
            using var documento = System.Text.Json.JsonDocument.Parse(File.ReadAllText(archivoDatosJsonAnterior));
            var raiz = documento.RootElement;
            string[] LeerCampo(string nombre) => raiz.TryGetProperty(nombre, out var valor)
                ? valor.EnumerateArray().Select(elemento => elemento.GetString() ?? "").ToArray()
                : Array.Empty<string>();

            var codigos = LeerCampo("Codigo");
            cantidad = Math.Min(codigos.Length, codigo.Length);
            Array.Copy(codigos, codigo, cantidad);
            Copiar(LeerCampo("Remitente"), remitente);
            Copiar(LeerCampo("Asunto"), asunto);
            Copiar(LeerCampo("TipoDocumento"), tipodedocumento);
            Copiar(LeerCampo("NumeroDocumento"), numerodeldocumento);
            Copiar(LeerCampo("Fecha"), fechas);
            Copiar(LeerCampo("Estado"), estados);
        }
        private static void Copiar(string[] origen, string[] destino)
        {
            Array.Copy(origen, destino, Math.Min(origen.Length, destino.Length));
        }
        public static void GuardarExpedientes()
        {
            Directory.CreateDirectory(carpetaDatos);
            var lineas = new List<string>
            {
                "Codigo|Remitente|Asunto|TipoDocumento|NumeroDocumento|Fecha|Estado"
            };
            for (int i = 0; i < cantidad; i++)
            {
                lineas.Add(string.Join("|", new[]
                {
                    codigo[i], remitente[i], asunto[i], tipodedocumento[i],
                    numerodeldocumento[i], fechas[i], estados[i]
                }.Select(EscaparCampo)));
            }

            File.WriteAllLines(archivoDatos, lineas, new UTF8Encoding(false));
        }
        private static string EscaparCampo(string valor)
        {
            return (valor ?? "").Replace("\\", "\\\\")
                .Replace("|", "\\|").Replace("\r", "\\r").Replace("\n", "\\n");
        }
        private static string[] ParsearLinea(string linea)
        {
            var campos = new List<string>();
            var campo = new StringBuilder();
            bool escapado = false;
            foreach (char caracter in linea)
            {
                if (escapado)
                {
                    campo.Append(caracter switch
                    {
                        'n' => '\n',
                        'r' => '\r',
                        _ => caracter
                    });
                    escapado = false;
                }
                else if (caracter == '\\')
                {
                    escapado = true;
                }
                else if (caracter == '|')
                {
                    campos.Add(campo.ToString());
                    campo.Clear();
                }
                else
                {
                    campo.Append(caracter);
                }
            }

            if (escapado) campo.Append('\\');
            campos.Add(campo.ToString());
            return campos.ToArray();
        }
        public FrmGestionExpedientes()
        {
            InitializeComponent();
        }
        void Registrar()
        {
            if (cantidad < codigo.Length)
            {
                codigo[cantidad] = txtcodigo.Text;
                remitente[cantidad] = txtremitente.Text;
                asunto[cantidad] = txtasunto.Text;
                tipodedocumento[cantidad] = cbtipodedocumento.Text;
                numerodeldocumento[cantidad] = txtnumerodeldocumento.Text;
                fechas[cantidad] = DateTime.Now.ToString("dd/MM/yyyy");
                estados[cantidad] = "Registrado";
                cantidad++;
                try
                {
                    GuardarExpedientes();
                }
                catch (Exception ex)
                {
                    cantidad--;
                    MessageBox.Show("No se pudo guardar el expediente: " + ex.Message,
                        "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                txasalida.Rows.Add(txtcodigo.Text,
                              txtremitente.Text,
                              txtasunto.Text,
                              cbtipodedocumento.Text,
                              txtnumerodeldocumento.Text);

                Limpiar();
            }
            else
            {
                MessageBox.Show("Se alcanzó el límite de registros");
            }
        }
        bool Validar()
        {
            if (txtcodigo.Text == "")
            {
                MessageBox.Show("Ingrese el código");
                txtcodigo.Focus();
                return false;
            }
            if (txtremitente.Text == "")
            {
                MessageBox.Show("Ingrese el remitente");
                txtremitente.Focus();
                return false;
            }
            if (txtasunto.Text == "")
            {
                MessageBox.Show("Ingrese el asunto");
                txtasunto.Focus();
                return false;
            }
            if (cbtipodedocumento.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el tipo de documento");
                cbtipodedocumento.Focus();
                return false;
            }
            if (txtnumerodeldocumento.Text == "")
            {
                MessageBox.Show("Ingrese el número del documento");
                txtnumerodeldocumento.Focus();
                return false;
            }
            long numero;
            if (long.TryParse(txtnumerodeldocumento.Text, out numero) == false)
            {
                MessageBox.Show("El número del documento solo debe tener dígitos");
                txtnumerodeldocumento.Focus();
                return false;
            }
            if (cbtipodedocumento.Text == "DNI" && txtnumerodeldocumento.Text.Length != 8)
            {
                MessageBox.Show("El DNI debe tener 8 dígitos");
                txtnumerodeldocumento.Focus();
                return false;
            }
            if (cbtipodedocumento.Text == "RUC" && txtnumerodeldocumento.Text.Length != 11)
            {
                MessageBox.Show("El RUC debe tener 11 dígitos");
                txtnumerodeldocumento.Focus();
                return false;
            }
            txasalida.Rows.Clear();
            for (int i = 0; i < cantidad; i++)
            {
                if (codigo[i] == txtcodigo.Text)
                {
                    MessageBox.Show("Ese código ya está registrado");
                    txtcodigo.Focus();
                    return false;
                }
            }

            return true;
        }
        void Limpiar()
        {
            txtcodigo.Clear();
            txtremitente.Clear();
            txtasunto.Clear();
            cbtipodedocumento.SelectedIndex = -1;
            txtnumerodeldocumento.Clear();
            txtcodigo.Focus();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void FrmGestionExpedientes_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < cantidad; i++)
            {
                txasalida.Rows.Add(codigo[i],
                    remitente[i],
                    asunto[i],
                    tipodedocumento[i],
                    numerodeldocumento[i]);
            }
        }
        private void FrmGestionExpedientes_FormClosing(object sender, FormClosingEventArgs e)
        {
            instancia = null;
        }
        private void bttregistrar_Click(object sender, EventArgs e)
        {
            if (Validar() == true)
            {
                Registrar();
            }
        }
        private void bttvalidar_Click(object sender, EventArgs e)
        {
            if (Validar() == true)
            {
                MessageBox.Show("Los datos son correctos");
            }
        }
        private void txtnumerodeldocumento_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
