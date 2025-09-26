using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Universidade.Repositorio;
using Universidade.Dominio;

namespace Universidade.Servico
{
    public class AlunoServico : IAlunoServico
    {
        private readonly IAlunoRepositorio _repositorio;

        public AlunoServico(IAlunoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public void AdicionarAluno(string nome, decimal nota)
        {
            var estudante = new Aluno(nome, nota);
            _repositorio.Salvar(estudante);
        }

        public List<Aluno> ObterTodos() => _repositorio.ObterTodos();
        public Aluno ObterPorId(int id) => _repositorio.ObterPorId(id);
        public void AtualizarAluno(Aluno aluno) => _repositorio.Atualizar(aluno);
        public void DeletarAluno(int id) => _repositorio.Deletar(id);
    }
}
