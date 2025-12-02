using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conjuntos
{
    internal class Accesos
    {
        // CONJUNTOS
        public HashSet<string> UsuariosRegistrados { get; private set; }
        public HashSet<string> UsuariosEnEvento { get; private set; }

        public Accesos()
        {
            UsuariosRegistrados = new HashSet<string>();
            UsuariosEnEvento = new HashSet<string>();
        }

        // Agregar usuario registrado
        public bool RegistrarUsuario(string usuario)
        {
            return UsuariosRegistrados.Add(usuario);
        }

        // Agregar usuario que entró al evento
        public bool RegistrarEntrada(string usuario)
        {
            return UsuariosEnEvento.Add(usuario);
        }

        // 1. Total de asistentes
        public int TotalAsistentes()
        {
            return UsuariosEnEvento.Count;
        }

        // 2. Entraron sin estar registrados
        public HashSet<string> NoRegistrados()
        {
            HashSet<string> resultado = new HashSet<string>(UsuariosEnEvento);
            resultado.ExceptWith(UsuariosRegistrados);
            return resultado;
        }

        // 3. Registrados que NO asistieron 
        public HashSet<string> NoAsistieron()
        {
            HashSet<string> resultado = new HashSet<string>(UsuariosRegistrados);
            resultado.ExceptWith(UsuariosEnEvento);
            return resultado;
        }

    }
}
