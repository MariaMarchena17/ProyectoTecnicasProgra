using LoginController;
using Models;
using FileHandler;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            IDataHandler<Users> manejadorJson;
            List<Users> usuarios;


            string archivoJson = "users.json";
            manejadorJson = new JsonHandler<Users>();
            usuarios = manejadorJson.LoadData(archivoJson);

            // Validar credenciales
            var loginController = new ValidateCredentials(usuarios);
            bool accesoPermitido = usuarios.Any(u => loginController.Validate(u.Username, u.Password) &&
                                                     u.Username == username &&
                                                     u.Password == password);

            if (accesoPermitido)
                Console.WriteLine("✅ Acceso concedido");
            else
                Console.WriteLine("❌ Credenciales inválidas");

        }
    }
}
