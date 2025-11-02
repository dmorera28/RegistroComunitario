using System.Collections.Generic;

namespace RegistroComunitario.Models
{
    public static class RepositorioParticipantes
    {
        private static List<Participante> lista = new List<Participante>();

        public static IEnumerable<Participante> ObtenerParticipantes()
        {
            return lista;
        }

        public static void AgregarParticipante(Participante participante)
        {
            lista.Add(participante);
        }
    }
}
