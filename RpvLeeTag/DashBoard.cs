using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using Impinj.OctaneSdk;

namespace LeeTagRpv
{
    public partial class DashBoard : Form
    {
        static ImpinjReader reader = new ImpinjReader();
        static string _sqlStr;
        static string _ipLector;

        public DashBoard()
        {
            InitializeComponent();
            var appSetings = ConfigurationManager.AppSettings;
            var connectionStrings = ConfigurationManager.ConnectionStrings;
            var appSettings = ConfigurationManager.AppSettings;
            CheckForIllegalCrossThreadCalls = false;
            _sqlStr = Environment.GetEnvironmentVariable("RPV_LEETAG_SQL_CONNECTION");
            if (string.IsNullOrWhiteSpace(_sqlStr) && connectionStrings["SqlStr"] != null)
            {
                _sqlStr = connectionStrings["SqlStr"].ConnectionString;
            }

            if (string.IsNullOrWhiteSpace(_sqlStr))
            {
                throw new ConfigurationErrorsException(
                    "Configure RPV_LEETAG_SQL_CONNECTION o SqlStr en el archivo de configuracion local.");
            }
            _ipLector = appSetings["IPLector"];
            grpLectura.Enabled = false;
            grpDatabase.Enabled = true;
        }
        private void OnTagsReported(ImpinjReader sender, TagReport report)
        {
            Tag tag = report.Tags.Last();
            Status("Tag leido");
            Lectura lectura = new Lectura()
            {
                Fecha = DateTime.Now,
                Antena = tag.AntennaPortNumber.ToString(),
                Tid = ConvertHex(tag.Tid.ToHexString()),
                Folio = ConvertHex(tag.Epc.ToHexString()).Substring(0, 8)
            };
            ShowData(lectura);
            reader.Stop();
            btnLeer.Enabled = true;
        }
        private string ConvertHex(String hexString)
        {
            try
            {
                string ascii = string.Empty;
                for (int i = 0; i < hexString.Length; i += 2)
                {
                    string hs = string.Empty;
                    hs = hexString.Substring(i, 2);
                    uint decval = System.Convert.ToUInt32(hs, 16);
                    char character = System.Convert.ToChar(decval);
                    ascii += character;
                }

                return ascii;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return string.Empty;
        }
        private void ShowData(Lectura lectura)
        {
            tbFolio.Text = lectura.Folio;
            tbFci.Text = lectura.Folio;

        }
        private void Detener(object sender, EventArgs e)
        {
            try
            {
                reader.Stop();
                btnLeer.Enabled = true;
            }
            catch (OctaneSdkException ex)
            {
                Console.WriteLine("Octane SDK excepción {0}", ex.Message);
                Status("Error al intentar leer la constancia");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excepcion {0}", ex.Message);
            }
        }
        private void Iniciar(object sender, EventArgs e)
        {
            try
            {
                reader.Start();
                btnLeer.Enabled = false;
                tbFolio.Text = "";
                Status("");
            }
            catch (OctaneSdkException ex)
            {
                Console.WriteLine("Octane SDK excepción {0}", ex.Message);
                Status("Error al intentar leer la constancia");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excepción {0}", ex.Message);
                Status("Error: " + ex.Message);
            }
        }        
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                reader.Connect(_ipLector);
                Settings settings = reader.QueryDefaultSettings();
                settings.Report.IncludeAntennaPortNumber = true;
                settings.ReaderMode = ReaderMode.AutoSetDenseReader;
                settings.SearchMode = SearchMode.DualTarget;
                settings.Session = 2;
                settings.Antennas.EnableAll();
                settings.Antennas.TxPowerMax = true;
                settings.Antennas.RxSensitivityMax = true;
                reader.ApplySettings(settings);
                reader.TagsReported += OnTagsReported;
                tbFolio.ReadOnly = true;
                grpLectura.Enabled = true;
                Status("Conevtado al lector en la  ip: " + _ipLector);
            }
            catch (OctaneSdkException ex)
            {
                Console.WriteLine("Octane SDK excepción {0}", ex.Message);
                Status("Octane SDK excepción: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Excepción {0}", ex.Message);
                Status("Excepción: " + ex.Message);
            }
        }
        private void Status(string mensaje)
        {
            tbStatus.Text = mensaje;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbPlacaBD.Text))
            {
                Status("Escriba el número de placa a buscar");
            }
            else
            {
                tbPlacaBD.Text = tbPlacaBD.Text.ToUpper();
                try
                {
                    using (var conn = new SqlConnection(_sqlStr))
                    {
                        conn.Open();
                        var cmd = conn.CreateCommand();
                        cmd.CommandText = " SELECT Veh_Niv FROM Vehiculos WHERE Veh_Placa = @Placa";
                        cmd.Parameters.AddWithValue("@Placa", tbPlacaBD.Text.Trim());
                        SqlDataReader result = cmd.ExecuteReader();
                        if (result.Read())
                        {
                            tbNivBD.Text = result["Veh_Niv"].ToString();
                            tbVin.Text = string.IsNullOrEmpty(tbVin.Text) ? tbNivBD.Text : tbVin.Text;
                        }
                        else
                        {
                            Status("Placa no encontrada en la base de datos");
                            tbNivBD.Text = "";
                            tbVin.Text = "";
                        }
                    }
                }
                catch
                {
                    Status("Error al acceder al servidor");
                }
            }
        }
    }
    public class Lectura
    {
        public DateTime Fecha { get; set; }
        public string Antena { get; set; }
        public string Folio { get; set; }
        public string Tid { get; set; }
    }
}
