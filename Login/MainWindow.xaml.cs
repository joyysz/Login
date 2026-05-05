using System.Windows;

namespace Login;

public partial class MainWindow : Window
{
    private const string USUARIO_PADRAO = "CaosTrap";
    private const string SENHA_PADRAO = "dlx";

    public MainWindow()
    {
        InitializeComponent();
    }

    private void BotaoLogin(object sender, RoutedEventArgs e)
    {
        //Inicio BotaoLogin
        var usuarioDigitado = tbUsuario.Text;
        var senhaDigitada = tbSenha.Text;

        if (string.IsNullOrWhiteSpace(usuarioDigitado) || string.IsNullOrWhiteSpace(senhaDigitada))
        {
            MessageBox.Show("Usuario e senha precisam ser informados", "Informação Pendente");
            return;
        }


        if (usuarioDigitado != USUARIO_PADRAO || senhaDigitada != SENHA_PADRAO)
        {
            // True
            MessageBox.Show("O usuario digitado está errado", "Erro");
            return;
        }

        MessageBox.Show("Boas Vindas, JoyJoy");
        var novaJanela = new Painel();
        novaJanela.Show();
    } // Fim BotaoLogin 

    private void BotaoCadastro(object sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }
} // Fim Main