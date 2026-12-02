using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace seProyectoCrediticio
{
    public partial class FormCaptura : Form
    {
        private readonly string _connectionString =
            "Server=3.128.144.165;Database=DB20222031052;User Id=anthony.trejo;Password=AT20222031052;Encrypt=True;TrustServerCertificate=True;";

        public FormCaptura()
        {
            InitializeComponent();
            this.btnGuardarInformacion.Click -= btnGuardarInformacion_Click;
            this.btnGuardarInformacion.Click += btnGuardarInformacion_Click;
        }

        private void FormCaptura_Load(object sender, EventArgs e)
        {
            cmbEstadoCivil.Items.Clear();
            cmbEstadoCivil.Items.AddRange(new object[] { "Soltero/a", "Casado/a", "Union Libre", "Divorciado/a", "Viudo/a" });
            cmbEstadoCivil.SelectedIndex = 0;

            cmbDependientes.Items.Clear();
            cmbDependientes.Items.AddRange(new object[] { 0, 1, 2, 3, 4, 5 });
            cmbDependientes.SelectedIndex = 0;

            cmbPlazo.Items.Clear();
            cmbPlazo.Items.AddRange(new object[]
            {
                "6 meses", "12 meses", "18 meses", "24 meses", "36 meses", "48 meses", "60 meses"
            });
            cmbPlazo.SelectedIndex = 1;

            cmbTipoEmpleo.Items.Clear();
            cmbTipoEmpleo.Items.AddRange(new object[] { "Permanente", "Temporal", "Independiente" });
            cmbTipoEmpleo.SelectedIndex = 0;

            cmbAntiguedad.Items.Clear();
            cmbAntiguedad.Items.AddRange(new object[]
            {
                "3 meses", "6 meses", "12 meses", "18 meses", "24 meses", "36 meses", "60 meses"
            });
            cmbAntiguedad.SelectedIndex = 2;

            cmbAnteriores.Items.Clear();
            cmbAnteriores.Items.AddRange(new object[] { 0, 1, 2, 3, 4, 5 });
            cmbAnteriores.SelectedIndex = 0;

            cmbMora.Items.Clear();
            cmbMora.Items.AddRange(new object[] { 0, 1, 2, 3, 4, 5 });
            cmbMora.SelectedIndex = 0;

            chkHistorial.Checked = false;
        }

        private static int ParseComboInt(ComboBox combo, int valorPorDefecto = 0)
        {
            string texto = combo.Text?.Trim() ?? string.Empty;
            if (int.TryParse(texto, out int valorDirecto))
            {
                return valorDirecto;
            }

            string soloDigitos = new string(texto.Where(char.IsDigit).ToArray());
            return int.TryParse(soloDigitos, out int valorExtraido) ? valorExtraido : valorPorDefecto;
        }

        private static SqlParameter CrearParametroDecimal(string nombre, decimal valor)
        {
            return new SqlParameter(nombre, SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 2,
                Value = valor
            };
        }

        private bool ValidarControles(
            out string nombre,
            out string identidad,
            out int edad,
            out decimal monto,
            out decimal ingresos,
            out decimal gastos)
        {
            nombre = txtNombre.Text.Trim();
            identidad = txtIdentidad.Text.Trim();
            edad = 0;
            monto = 0m;
            ingresos = 0m;
            gastos = 0m;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor ingresa el nombre completo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(identidad))
            {
                MessageBox.Show("Por favor ingresa el número de identidad.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentidad.Focus();
                return false;
            }

            if (!int.TryParse(txtEdad.Text.Trim(), out edad) || edad <= 0)
            {
                MessageBox.Show("Ingresa una edad válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdad.Focus();
                return false;
            }

            string montoTexto = txtMonto.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(montoTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out monto) || monto <= 0)
            {
                MessageBox.Show("Ingresa un monto solicitado numérico válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.Focus();
                return false;
            }

            string ingresosTexto = txtIngresos.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(ingresosTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out ingresos) || ingresos < 0)
            {
                MessageBox.Show("Ingresa un monto de ingreso mensual válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIngresos.Focus();
                return false;
            }

            string gastosTexto = txtGastos.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(gastosTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out gastos) || gastos < 0)
            {
                MessageBox.Show("Ingresa un monto de gastos mensuales válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGastos.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardarInformacion_Click(object sender, EventArgs e)
        {
            if (!ValidarControles(
                out string nombre,
                out string identidad,
                out int edad,
                out decimal monto,
                out decimal ingresos,
                out decimal gastos))
            {
                return;
            }

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("spGuardarSolicitud", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@IDSolicitud", SqlDbType.Int).Value = 0;
                    cmd.Parameters.Add("@NombreCompleto", SqlDbType.VarChar, 150).Value = nombre;
                    cmd.Parameters.Add("@Identidad", SqlDbType.VarChar, 30).Value = identidad;
                    cmd.Parameters.Add("@Edad", SqlDbType.Int).Value = edad;
                    cmd.Parameters.Add("@EstadoCivil", SqlDbType.VarChar, 30).Value = cmbEstadoCivil.Text.Trim();
                    cmd.Parameters.Add("@Dependientes", SqlDbType.Int).Value = ParseComboInt(cmbDependientes);
                    cmd.Parameters.Add(CrearParametroDecimal("@MontoSolicitado", monto));
                    cmd.Parameters.Add("@PlazoMeses", SqlDbType.Int).Value = ParseComboInt(cmbPlazo, 12);
                    cmd.Parameters.Add("@DestinoCredito", SqlDbType.VarChar, 300).Value = txtDestino.Text.Trim();
                    cmd.Parameters.Add("@TipoEmpleo", SqlDbType.VarChar, 30).Value = cmbTipoEmpleo.Text.Trim();
                    cmd.Parameters.Add("@AntiguedadMeses", SqlDbType.Int).Value = ParseComboInt(cmbAntiguedad);
                    cmd.Parameters.Add(CrearParametroDecimal("@IngresoMensual", ingresos));
                    cmd.Parameters.Add(CrearParametroDecimal("@GastosMensuales", gastos));
                    cmd.Parameters.Add("@OtrasObligaciones", SqlDbType.VarChar, 300).Value =
                        string.IsNullOrWhiteSpace(textBox1.Text) ? (object)DBNull.Value : textBox1.Text.Trim();
                    cmd.Parameters.Add("@PoseeHistorial", SqlDbType.Bit).Value = chkHistorial.Checked;
                    cmd.Parameters.Add("@CreditosAnteriores", SqlDbType.Int).Value = ParseComboInt(cmbAnteriores);
                    cmd.Parameters.Add("@CreditosEnMora", SqlDbType.Int).Value = ParseComboInt(cmbMora);

                    conn.Open();
                    int idGuardado = Convert.ToInt32(cmd.ExecuteScalar());

                    MessageBox.Show($"Guardado correctamente. ID Solicitud: {idGuardado}",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Esa identidad ya está registrada.",
                    "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}