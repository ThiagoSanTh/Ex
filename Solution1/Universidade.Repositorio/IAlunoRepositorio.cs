using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Universidade.Dominio;

namespace Universidade.Repositorio
{
    public interface IAlunoRepositorio
    {
        void Salvar(Aluno aluno);
        List<Aluno> ObterTodos();
        Aluno ObterPorId(int id);
        void Atualizar(Aluno aluno);
        void Deletar(int id);


    }
}
