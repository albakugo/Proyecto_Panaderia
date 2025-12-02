using System;

namespace Proyecto_Panaderia.Backend.Modelo
{
    public class clsUsuario
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Usuario { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PasswordHash { get; set; } 
        public string Rol { get; set; }
    }
}