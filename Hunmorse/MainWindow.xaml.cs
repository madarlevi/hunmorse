using System;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Hunmorse;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public string? textbox;
    public Random rnd = new Random();
    public string betukki = "";
    public bool ang = false;
    public bool ang2 = false;
    public List<string> angolbetu = new List<string>
        {
            "alma", "barat", "haz", "nap", "feny", "fa", "viz", "to", "hegy", "felho",
            "kutya", "macska", "sal", "szel", "kutatas", "tanulas", "iskola", "kerek", "taska", "auto",
            "kep", "haboru", "beke", "szam", "tortenelem", "nyar", "tel", "tavasz", "osz", "szabadsag",
            "holnap", "mult", "jovo", "csalad", "gyermek", "baratsag", "munka", "keplelet", "alom", "sziv",
            "szamitogep", "programozas", "szeretet", "bizalom", "nyelv", "konyv", "film", "zene", "tanc", "hang",
            "fold", "eg", "vizese", "rozsa", "kert", "szoba", "lakas", "szekreny", "asztal", "szek",
            "ablak", "ajto", "villamos", "busz", "vonat", "tavolsag", "sebesseg", "ut", "varos", "falu",
            "ter", "domb", "var", "templom", "szent", "kiraly", "kiralyno", "had", "csata", "birodalom",
            "orszag", "vilag", "tenger", "ocean", "sziget", "faj", "ember", "allat", "noveny", "minoseg",
            "szolgaltatas", "termek", "vallalkozas", "gazdasag", "politika", "torveny", "biro", "ugyved", "rendorseg",
            "kepviselet", "hatar", "fegyver", "eszkoz", "szolgalat", "katona", "rendeles", "munkahely", "penz"
        };
    public List<string> magyarbetu = new List<string>
        {
            "alma", "körte", "szilva", "barack", "dinnye", "eper", "málna", "ribizli", "banán", "szőlő",
            "citrom", "narancs", "mandarin", "füge", "kivi", "mangó", "papaya", "gránátalma", "meggy", "cseresznye",
            "gesztenye", "pisztácia", "mogyoró", "dió", "mandula", "szeder", "bodza", "áfonya", "homoktövis", "csipkebogyó",
            "tőzegáfonya", "szamóca", "datolya", "kókusz", "avokádó", "szafaládé", "sajt", "tej", "vaj", "kefír",
            "joghurt", "túró", "sonka", "kolbász", "szalámi", "tarja", "oldalas", "csülök", "hurka", "velő",
            "bárány", "marha", "csirke", "pulyka", "kacsa", "liba", "fürj", "pisztráng", "ponty", "lazac",
            "tonhal", "makréla", "harcsa", "sügér", "rák", "kagyló", "polip", "tintahal", "busa", "tőkehal",
            "fogas", "csuka", "keszeg", "angolna", "szardínia", "hering", "kecsege", "viza", "sügér", "kaviár",
            "homár", "csigahús", "békahús", "szalonna", "hurka", "kenyér", "zsemle", "kifli", "bagett", "kalács",
            "fánk", "rétes", "pogácsa", "piskóta", "mézeskalács", "keksz", "torta"
        };
    public List<(string sima, string mors)> morse = new()
    {
        ("a", ".-"), ("á", ".--.-"), ("b", "-..."), ("c", "-.-."), ("d", "-.."), ("e", "."), ("é", "..-.."), ("f", "..-.") , ("g", "--."), ("h", "...."),
        ("i", ".."), ("j", ".---"), ("k", "-.-"), ("l", ".-.."), ("m", "--"), ("n", "-.") , ("o", "---"), ("ó", "---."), ("ö", "---."), ("ő", "---."), ("p", ".--."), ("q", "--.-"),
        ("r", ".-."), ("s", "..."), ("t", "-"), ("u", "..-"), ("ú", "..--"), ("ü", "..--"), ("ű", "..--"), ("v", "...-"), ("w", ".--"), ("x", "-..-"), ("y", "-.--"), ("z", "--..")
    };

    public MainWindow()
    {
        InitializeComponent();
        folyton();
    }
    private async void folyton()
    {
        while (true)
        {
            ang = check.IsChecked ?? false;
            if (ang != ang2)
            {
                betukki = "";
                ang2 = ang;
            }
            while (betukki.Length < 10)
            {
                if (ang)
                {
                    int index = rnd.Next(angolbetu.Count);
                    betukki += angolbetu[index];
                }
                else
                {
                    int index = rnd.Next(magyarbetu.Count);
                    betukki += magyarbetu[index];
                }
            }
            t1.Text = Convert.ToString(betukki[0]);
            t2.Text = Convert.ToString(betukki[1]);
            t3.Text = Convert.ToString(betukki[2]);
            t4.Text = Convert.ToString(betukki[3]);
            t5.Text = Convert.ToString(betukki[4]);
            t6.Text = Convert.ToString(betukki[5]);
            t7.Text = Convert.ToString(betukki[6]);
            t8.Text = Convert.ToString(betukki[7]);
            await Task.Delay(10);
        }
    }
    private void TextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            textbox = bemenet.Text;
            for (int i = 0; i < textbox.Length; i++)
            {
                if (textbox[i] == '.' ||  textbox[i] == '-')
                {
                    bemenet.Text = "";
                }
                else
                {
                    MessageBox.Show("Csak '.' és '-' lehet a bemenetben");
                    bemenet.Text = "";
                    textbox = "";
                    break;
                }
            }
            if (textbox.Length > 0)
            {
                if ((morse.FirstOrDefault(m => m.mors == textbox).sima ?? "?") == Convert.ToString(betukki[0]))
                {
                    betukki = betukki.Substring(1);
                }
            }
        }
    }

}