namespace maui4_2;


public partial class MainPage : ContentPage
{

    private bool isVisible = false;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnToggleSecretClicked(object sender, EventArgs e)
    {

        if (isVisible)
        {
            SecretLabel.Text = "Sekretna wiadomość: ***";
            isVisible = false;
        }
        else
        {
            SecretLabel.Text = "Sekretna wiadomość: To jest sekret!";
            isVisible = true;
        }
    }
}