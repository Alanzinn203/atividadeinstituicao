using Modelo;
using Persistencia;
using System.Collections.Generic;

namespace Servico
{
    public class DisciplinaServico
    {
       
        private DisciplinaDAL disciplinaDAL = new DisciplinaDAL();

        public void Gravar(Disciplina disciplina)
        {
            disciplinaDAL.Gravar(disciplina);
        }

        public List<Disciplina> ObterTodas()
        {
            return disciplinaDAL.ObterTodas();
        }

        public Disciplina ObterPorId(long disciplinaId)
        {
            return disciplinaDAL.ObterPorId(disciplinaId);
        }

        public void Remover(long disciplinaId)
        {
            disciplinaDAL.Remover(disciplinaId);
        }
    }
}