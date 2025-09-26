using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Universidade.Dominio;

namespace Universidade.Servico
{
    public interface IAlunoServico
    {
        void AdicionarAluno(string nome, decimal nota);
        List<Aluno> ObterTodos();
        Aluno ObterPorId(int id);
        void AtualizarAluno(int id, string nome, decimal nota);
        void DeletarAluno(int id);

    }
}
