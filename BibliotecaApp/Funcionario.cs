using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaApp
{
    class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }

        public void RegistrarEmprestimo(Biblioteca biblioteca, Usuario usuario, Livro livro)
        {
            if (!livro.Disponivel)
            {
                Console.WriteLine("Livro não está disponível!");
                return;
            }

            Emprestimo emp = new Emprestimo
            {
                LivroEmprestado = livro,
                Usuario = usuario,
                DataEmprestimo = DateTime.Now,
                DataDevolucao = DateTime.Now.AddDays(7)
            };

            usuario.Historico.Add(emp);
            livro.Disponivel = false;

            biblioteca.Emprestimos.Add(emp);

            Console.WriteLine($"Empréstimo registrado por {Nome} para {usuario.Nome}");
        }
    }
}
