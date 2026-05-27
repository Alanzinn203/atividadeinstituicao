using Microsoft.EntityFrameworkCore;
using Modelo;
using System.Collections.Generic;
using System.Linq;

namespace Persistencia
{
    public class DisciplinaDAL
    {
        

        public List<Disciplina> ObterTodas()
        {
            using (var context = new EFContext())
            {
                
                return context.Disciplinas.Include(d => d.Curso).ToList();
            }
        }

        public Disciplina ObterPorId(long disciplinaId)
        {
            using (var context = new EFContext())
            {
                var disciplina = context.Disciplinas.Single(d => d.DisciplinaId == disciplinaId);
                context.Entry(disciplina).Reference(d => d.Curso).Load();
                return disciplina;
            }
        }

        public void Gravar(Disciplina disciplina)
        {
            using (var context = new EFContext())
            {
                if (disciplina.DisciplinaId > 0)
                    context.Entry(disciplina).State = EntityState.Modified;
                else
                    context.Disciplinas.Add(disciplina);

                context.SaveChanges();
            }
        }

        public void Remover(long disciplinaId)
        {
            using (var context = new EFContext())
            {
                var disciplina = context.Disciplinas.Single(d => d.DisciplinaId == disciplinaId);
                context.Disciplinas.Remove(disciplina);
                context.SaveChanges();
            }
        }
    }
}