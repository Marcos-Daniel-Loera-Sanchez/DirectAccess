using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DirectAccess
{
    public partial class Form1 : Form
    {
        const int TAM_NOMBRE = 20;
        const int TAM_REGISTRO = 48;

        string archivo = "datos.dat";
        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();
        }
        void ConfigurarGrid()
        {
            dataGridView1.AllowUserToAddRows = false; 
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Name", "Name");
            dataGridView1.Columns.Add("Age", "Age");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (!File.Exists(archivo))
            {
                using (FileStream fs = new FileStream(
                    archivo,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.ReadWrite))
                {
                }
            }

            CargarGrid();
            MessageBox.Show("Archivo creado correctamente");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            using (FileStream fs = new FileStream(
         archivo,
         FileMode.OpenOrCreate,
         FileAccess.Write,
         FileShare.ReadWrite))
            {
                fs.Seek(0, SeekOrigin.End);

                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write(int.Parse(txtID.Text));
                    bw.Write(FijarCadena(txtName.Text));
                    bw.Write(int.Parse(txtAge.Text));
                    bw.Flush();
                }
            }

            CargarGrid();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!File.Exists(archivo))
            {
                MessageBox.Show("Archivo no existe");
                return;
            }

            int idBuscado = int.Parse(txtID.Text);

            using FileStream fs = new FileStream(
                archivo,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite);

            using BinaryReader br = new BinaryReader(fs);

            fs.Seek(0, SeekOrigin.Begin);

            int filaGrid = 0;

            while (fs.Position < fs.Length)
            {
                int id = br.ReadInt32();
                string nombre = LeerCadena(br);
                int edad = br.ReadInt32();

                if (id == -1)
                    continue; 

                if (id == idBuscado)
                {
                    txtName.Text = nombre;
                    txtAge.Text = edad.ToString();

                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[filaGrid].Selected = true;
                    dataGridView1.FirstDisplayedScrollingRowIndex = filaGrid;

                    MessageBox.Show("Registro encontrado");
                    return;
                }

                filaGrid++;
            }

            MessageBox.Show("Registro no encontrado");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!File.Exists(archivo))
            {
                MessageBox.Show("Archivo no existe");
                return;
            }

            int idBuscado = int.Parse(txtID.Text);

            using FileStream fs = new FileStream(
                archivo,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.ReadWrite);

            using BinaryReader br = new BinaryReader(fs);
            using BinaryWriter bw = new BinaryWriter(fs);

            fs.Seek(0, SeekOrigin.Begin);

            while (fs.Position < fs.Length)
            {
                long posicionRegistro = fs.Position;

                int id = br.ReadInt32();
                br.ReadChars(TAM_NOMBRE);
                br.ReadInt32();

                if (id == idBuscado)
                {
                    fs.Seek(posicionRegistro, SeekOrigin.Begin);

                    bw.Write(idBuscado);
                    bw.Write(FijarCadena(txtName.Text));
                    bw.Write(int.Parse(txtAge.Text));
                    bw.Flush();

                    CargarGrid();
                    MessageBox.Show("Registro actualizado");
                    return;
                }
            }

            MessageBox.Show("Registro no encontrado");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!File.Exists(archivo))
            {
                MessageBox.Show("Archivo no existe");
                return;
            }

            int idBuscado = int.Parse(txtID.Text);

            using FileStream fs = new FileStream(
                archivo,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.ReadWrite);

            using BinaryReader br = new BinaryReader(fs);
            using BinaryWriter bw = new BinaryWriter(fs);

            fs.Seek(0, SeekOrigin.Begin);

            while (fs.Position < fs.Length)
            {
                long posicionRegistro = fs.Position;

                int id = br.ReadInt32();
                br.ReadChars(TAM_NOMBRE);
                br.ReadInt32();

                if (id == idBuscado)
                {
                    fs.Seek(posicionRegistro, SeekOrigin.Begin);

                    bw.Write(-1);                 
                    bw.Write(FijarCadena(""));
                    bw.Write(0);
                    bw.Flush();

                    CargarGrid();
                    MessageBox.Show("Registro eliminado");
                    return;
                }
            }

            MessageBox.Show("Registro no encontrado");
        }
        void CargarGrid()
        {
            dataGridView1.Rows.Clear();

            if (!File.Exists(archivo)) return;

            using FileStream fs = new FileStream(
                archivo,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite);

            if (fs.Length == 0) return;

            using BinaryReader br = new BinaryReader(fs);

            while (fs.Position < fs.Length)
            {
                int id = br.ReadInt32();
                string nombre = LeerCadena(br);
                int edad = br.ReadInt32();

                if (id != -1)
                    dataGridView1.Rows.Add(id, nombre, edad);
            }
        }
        char[] FijarCadena(string texto)
        {
            texto = texto.PadRight(TAM_NOMBRE);
            return texto.Substring(0, TAM_NOMBRE).ToCharArray();
        }

        string LeerCadena(BinaryReader br)
        {
            char[] chars = br.ReadChars(TAM_NOMBRE);
            return new string(chars).Trim();
        }
        void AsegurarArchivo()
        {
            if (!File.Exists(archivo))
            {
                using FileStream fs = File.Create(archivo);
            }
        }
    }
}
