using System.Collections.Generic;
using SegundoProjeto;

namespace Modelo
{
    public class Aluno
    {
        public string RegistroAcademico { get; set; }
        public string Nome { get; set; }
        public HashSet<Curso> Cursos { get; } = new HashSet<Curso>();
    }
}