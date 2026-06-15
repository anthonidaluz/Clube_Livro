using Clube_Livro.Compartilhado;
using Clube_Livro.Utilidades;
using ClubeDaLeitura.ConsoleApp.ModuloAmigo;
using ClubeDaLeitura.ConsoleApp.ModuloRevista;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clube_Livro.ModuloEmprestimo
{

    public enum StatusEmprestimo
    {
        Aberto,
        Concluido,
        Atrasado
    }

    public class Emprestimo : EntidadeBase
    {
        public Revista Revista { get; private set; }
        public Amigo Amigo { get; private set; }
        public StatusEmprestimo Status { get; set; }
        public DateTime DataAbertura { get; private set; }
        public DateTime DataConclusaoPrevista
        {
            get
            {
                int diasDeEmprestimo = Revista.Caixa.DiasDeEmprestimo;

                DateTime dataConclusaoPrevista = DataAbertura.AddDays(diasDeEmprestimo);

                return dataConclusaoPrevista;
            }
        }

        public Emprestimo(Revista revista, Amigo amigo)
        {
            Id = GeradorIds.ObterIdEmprestimo();
            DataAbertura = DateTime.Now;
            Status = StatusEmprestimo.Aberto;

            Revista = revista;
            Amigo = amigo;
        }

        public override void Atualizar(EntidadeBase entidadeAtualizada)
        {
            Emprestimo emprestimoAtualizado = (Emprestimo)entidadeAtualizada;

            Status = emprestimoAtualizado.Status;
        }
    }
}