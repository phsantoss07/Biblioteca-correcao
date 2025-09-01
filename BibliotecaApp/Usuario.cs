using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    class Usuario
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public List<Emprestimo> Historico { get; set; }

        public Usuario(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
            Historico = new List<Emprestimo>();
        }

        public void MostrarHistorico()
        {
            if (Historico.Count == 0)
            {
                Console.WriteLine("Nenhum empréstimo realizado.");
                return;
            }

            foreach (var e in Historico)
            {
                Console.WriteLine($"{e.LivroEmprestado.Titulo} - {e.DataEmprestimo.ToShortDateString()}");
            }
        }
    }
}
