using Clube_Livro.Compartilhado;
using Clube_Livro.ModuloCaixa;

TelaCaixa telaCaixa = new TelaCaixa();
TelaPrincipal telaPrincipal = new TelaPrincipal();

while (true)
{
    string opcaoMenuTelaPrincipal = telaPrincipal.ObterOpcaoMenuPrincipal();

    if (opcaoMenuTelaPrincipal == "S")
    {
        break;
    }

    if (opcaoMenuTelaPrincipal == "1") // caixas
    {
        string? opcaoMenuInterno = telaCaixa.ObterOpcaoMenu();

        if (opcaoMenuInterno == "S")
        {

        }
        if (opcaoMenuInterno == "1")
        {

        }
        else if (opcaoMenuInterno == "2")
        {

        }
        else if (opcaoMenuInterno == "3")
        {

        }
        else if (opcaoMenuInterno == "4")
        {

        }

    }
    else if (opcaoMenuTelaPrincipal == "2") // revistas
    {

    }

    else if (opcaoMenuTelaPrincipal == "3") // amigos
    {

    }
    else if (opcaoMenuTelaPrincipal == "4") // empréstimos
    {

    }

}
