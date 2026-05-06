using System.Windows;
using System.Windows.Media.Imaging;

namespace Login;

public partial class Painel : Window
{
    private readonly int tempoMaximo = 30;

    public Painel()
    {
        InitializeComponent();
    }

    private void BotaoBuscarImagem(object sender, RoutedEventArgs e)
    {
        {
            var nomeEstudante = tbEstudanteNome.Text;

            // Estrutura Switch-case 
            switch (nomeEstudante.ToLower())
            {
                case "joyce ferreira":
                    ImagemAluna.Source =
                        CriarImagem(
                            "https://w7.pngwing.com/pngs/189/183/png-transparent-smiley-the-snowman-lr-face-smiley-animal.png");
                    break;

                case "rebecca dias":
                    ImagemAluna.Source =
                        CriarImagem(
                            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQmnJLuF6ax49OaMg2AGuygJyS8u8ME04NNjQ&s");
                    break;

                case "adrielly marques":
                    ImagemAluna.Source =
                        CriarImagem(
                            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSdWnlngMn-qmCm1LK-A583ODVcKor68HkNow&s");
                    break;

                case "isabela magela":
                    ImagemAluna.Source =
                        CriarImagem("https://static.escolakids.uol.com.br/2022/05/raposa-artico.jpg");
                    break;

                case "sarah veiga":
                    ImagemAluna.Source =
                        CriarImagem(
                            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQuGobk_wmgrga8PcCfN0H-SxWUJXwnLpii1Q&s");
                    break;

                case "yatra":
                    ImagemAluna.Source =
                        CriarImagem(
                            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRLIV6lCvXdgSl-cBsQ-GXF4nYcOaOQCtmrVw&s");
                    break;

                case "laura":
                    ImagemAluna.Source =
                        CriarImagem(
                            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSV3erqVvmpD0w6LU_F_38-wT50-TCe0jNabQ&s");
                    break;

                case "fernanda":
                    ImagemAluna.Source =
                        CriarImagem(
                            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTo_xtBuF0NJbxFhUIDqemj8NmpLaJITshCDQ&s");
                    break;

                case "rebeca spindola":
                    ImagemAluna.Source =
                        CriarImagem("https://img.daquidali.com.br/2026/02/cachorro-meme-h3-1-img-2.jpg");
                    break;

                default:
                    ImagemAluna.Source = CriarImagem("pack://application:,,,/Images/padrao.jpg");
                    break;
            }
        }
    }

    private static BitmapImage CriarImagem(string url)
    {
        var imagemBitmap = new BitmapImage();
        imagemBitmap.BeginInit();
        imagemBitmap.UriSource = new Uri(url);
        imagemBitmap.EndInit();
        return imagemBitmap;
    }

    private async void GerenciarContagemRegressiva()
    {
        var contador = 0;

        while (contador < tempoMaximo)
        {
            await Task.Delay(1000);
            contador++;
            displayTemporizador.Text = $"Contagem Regressiva: {tempoMaximo - contador}s";
        }

        Close();
    }

    private void QuandoJanelaAbrir(object sender, RoutedEventArgs e)
    {
        GerenciarContagemRegressiva();
    }
}