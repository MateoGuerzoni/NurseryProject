using System;
using System.Linq;
using Dominio.Interfaces;
using System.ComponentModel.DataAnnotations;


namespace Dominio.Modelos
{
    public class Usuario : IValidar
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required]
        public string mail { get; set; }

        [Required]
        public string password { get; set; }

        public bool Validar()
        {
            bool valido = false;
            if (mail != null && password != null)
            {
                if (IsValidPassword(password) && IsValidEmail(mail))
                {
                    valido = true;
                }
            }

            return valido;

        }
        
        //Metodo de validacion propio de C#
        bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        //Uso de Linq para chequear los caracteres de la contraseña
        bool IsValidPassword(string password)
        {
            bool exito = false;
            bool tieneMayusculas = password.Any(c => char.IsUpper(c));
            bool tieneMinusculas = password.Any(c => char.IsLower(c));
            bool tieneNumeros = password.Any(c => char.IsDigit(c));

            if (password.Length >= 6 && tieneMayusculas && tieneMinusculas && tieneNumeros)
            {
                exito = true;
            }

            return exito;
        }

        public Usuario()
        {
        }
    }
}
