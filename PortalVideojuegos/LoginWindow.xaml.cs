using System;
using System.Windows;
using MySql.Data.MySqlClient;

namespace PortalVideojuegos
{
    public partial class LoginWindow : Window
    {
        private int intentosFallidos;
        private bool estaBloqueado;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void IniciarSesion_Click(object sender, RoutedEventArgs e)
        {
            if (estaBloqueado)
            {
                MessageBox.Show("El usuario se encuentra bloqueado temporalmente por exceder los intentos.", "Usuario bloqueado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string usuario = txtUsuario.Text.Trim();
            string password = txtContrasena.Password;
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Introduzca datos en todos los campos.", "Campos vacíos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (DatabaseHelper.ValidarCredenciales(usuario, password))
                {
                    intentosFallidos = 0;
                    MessageBox.Show("¡Inicio de sesión exitoso!", "Bienvenido", MessageBoxButton.OK, MessageBoxImage.Information);
                    new MainWindow().Show();
                    Close();
                    return;
                }

                intentosFallidos++;
                if (intentosFallidos >= 3)
                {
                    estaBloqueado = true;
                    MessageBox.Show("Se ha bloqueado temporalmente el acceso tras 3 intentos fallidos.", "Bloqueo de seguridad", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de autenticación", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (MySqlException)
            {
                MessageBox.Show("No se pudo conectar con MySQL. Compruebe que el servicio está iniciado y que la configuración es correcta.", "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo iniciar sesión: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NuevoUsuario_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtContrasena.Password;
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Introduzca un usuario y una contraseña para crear la cuenta.", "Campos vacíos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                DatabaseHelper.CrearUsuario(usuario, password);
                MessageBox.Show("Usuario creado correctamente. Ya puede iniciar sesión.", "Alta correcta", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("El usuario ya existe.", "Usuario duplicado", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (MySqlException)
            {
                MessageBox.Show("No se pudo conectar con MySQL. Compruebe que el servicio está iniciado y que la configuración es correcta.", "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo crear el usuario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void AccesoPruebas_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }

        private void Salir_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    }
}
