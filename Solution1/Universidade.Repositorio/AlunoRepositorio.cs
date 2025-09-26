using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Universidade.Dominio;

namespace Universidade.Repositorio
{
    public class AlunoRepositorio : IAlunoRepositorio
    {
        private readonly List<Aluno> _alunos = new();
        private int _proximoId = 1;

        public void Salvar(Aluno aluno)
        {
            aluno.Id = _proximoId++;
            _alunos.Add(aluno);
        }

        public List<Aluno> ObterTodos() => _alunos;
        public Aluno ObterPorId(int id) => _alunos.FirstOrDefault(a => a.Id == id);
        public void Atualizar(Aluno aluno)
        {
            var existente = ObterPorId(aluno.Id);
            if (existente != null)
            {
                existente.Nome = aluno.Nome;
                existente.Nota = aluno.Nota;
            }
        }

        public void Deletar(int id)
        {
            var aluno = ObterPorId(id);
            if (aluno != null) _alunos.Remove(aluno);
        }

    }
}
