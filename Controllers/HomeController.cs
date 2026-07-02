using Microsoft.AspNetCore.Mvc;
using miprimeraweb.Models;
using System.Diagnostics;
using MySql.Data.MySqlClient;

namespace miprimeraweb.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            using (MySqlConnection conexion = new MySqlConnection(_connectionString))
            {
                try
                {
                    conexion.Open();

                    ViewBag.MensajeConexion = "Conexión web exitosa a MYSQL usando appsettings.json!";
                    ViewBag.EstiloConexion = "success";
                }
                catch (MySqlException ex)
                {
                    ViewBag.MensajeConexion = "Error al conectar a MYSQL: " + ex.Message;
                    ViewBag.EstiloConexion = "danger";
                }
            }

            return View();
        }
    }
}