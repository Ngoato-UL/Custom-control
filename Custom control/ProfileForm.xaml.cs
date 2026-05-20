namespace Custom_control;

public partial class ProfileForm : ContentView
{
	public ProfileForm()
	{
		InitializeComponent();

	}

	//BindableProperty

	public static readonly BindableProperty ProfileImageProperty =
		BindableProperty.Create( 
			nameof(ProfileImage),
			typeof(ImageSource),
			typeof(ProfileForm),
			null);

	public static readonly BindableProperty NameProperty =
		BindableProperty.Create(
			nameof(Name),
			typeof(string),
			typeof(ProfileForm),
			string.Empty);

	public static readonly BindableProperty SurnameProperty =
		BindableProperty.Create(
			nameof(Surname),
			typeof(string),
			typeof(ProfileForm),
			string.Empty);

	public static readonly BindableProperty EmailProperty =
		BindableProperty.Create(
			nameof(Email),
			typeof(string),
			typeof(ProfileForm),
			string.Empty);

	//Property
	public ImageSource ProfileImage
	{
		get => (ImageSource)GetValue(ProfileImageProperty);
		set => SetValue(ProfileImageProperty, value);
    }

	public string Name
	{
		get => (string)GetValue(NameProperty);
		set => SetValue(NameProperty, value);
	}

	public string Surname
	{
		get => (string)GetValue(SurnameProperty);
		set => SetValue(SurnameProperty, value);
	}

	public string Email
			{
		get => (string)GetValue(EmailProperty);
		set => SetValue(EmailProperty, value);
	}

    //Save button click event handler
	public event EventHandler SaveButtonClicked;


    private void Button_Clicked(object sender, EventArgs e)
	{
		
    }
}