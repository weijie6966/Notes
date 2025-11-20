namespace Notes.Views;

[QueryProperty(nameof(ItemId),nameof(ItemId))]
public partial class NotesPage : ContentPage
{
	//string _filename = Path.Combine(FileSystem.AppDataDirectory, "notes.txt");

	public string ItemId
	{
		set { LoadNote(value); }
	}

    public NotesPage()
	{
		InitializeComponent();

		string appDataPath = FileSystem.AppDataDirectory;
		string randonFileName = $"{Path.GetRandomFileName()}.notes.txt";

		LoadNote(Path.Combine(appDataPath, randonFileName));
    }

	private void LoadNote(string fileName) 
	{ 
		Models.Notes noteModel = new Models.Notes();
		noteModel.Filename = fileName;

		if (File.Exists(fileName))
		{
			noteModel.Date= File.GetCreationTime(fileName);
			noteModel.Text = File.ReadAllText(fileName);
        }

		BindingContext = noteModel;
    }

	//private void SaveButton_Clicked(object sender, EventArgs e)
	//{
	//	File.WriteAllText(_filename, TextEditor.Text);
 //   }
	//private void DeleteButton_Clicked(object sender, EventArgs e)
	//{
	//	if (File.Exists(_filename))
	//		File.Delete(_filename);
	//	TextEditor.Text = string.Empty;
	//}

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Notes note)
            File.WriteAllText(note.Filename, TextEditor.Text);

        await Shell.Current.GoToAsync("..");
    }

    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Notes note)
        {
            // Delete the file.
            if (File.Exists(note.Filename))
                File.Delete(note.Filename);
        }
        await Shell.Current.GoToAsync("..");
    }
}