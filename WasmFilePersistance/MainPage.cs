using System.Linq;

namespace WasmFilePersistance;

public sealed partial class MainPage : Page
{
    const string TestFileName = "test.txt";
    private TextBlock TextBlock;
    
    public MainPage()
    {
        this
            .Background(ThemeResource.Get<Brush>("ApplicationPageBackgroundThemeBrush"))
            .Content(new StackPanel()
                .VerticalAlignment(VerticalAlignment.Center)
                .HorizontalAlignment(HorizontalAlignment.Center)
                .Children(
                    new TextBlock()
                        .Name(out TextBlock)
                        .Text("Hello Uno Platform!")
                ));

        Loaded += OnMainPageLoaded;
    }

    private async void OnMainPageLoaded(object sender, RoutedEventArgs e)
    {
        
        
        var files = await ApplicationData.Current.LocalFolder.GetFilesAsync();
        if (!files.Any(f => f.Name == TestFileName))
        {
            Console.WriteLine("Test file not found");
            System.Diagnostics.Debug.WriteLine("Test file not found");
            var file = await ApplicationData.Current.LocalFolder.CreateFileAsync(TestFileName, CreationCollisionOption.ReplaceExisting);
            await using var stream = await file.OpenStreamForWriteAsync();
            await using var writer = new StreamWriter(stream);
            await writer.WriteAsync("0");
        }
        
        
        var readFile = await https://platform.uno/docs/articles/features/windows-storage.html.GetFileAsync(TestFileName);
        if (readFile != null)
        {
            await using var readStream = await readFile.OpenStreamForReadAsync();
            using var reader = new StreamReader(readStream);
            var line = await reader.ReadLineAsync();
            TextBlock.Text = line;
        }
        var count = int.Parse(TextBlock.Text);
        count++;
        
        var writeFile = await ApplicationData.Current.LocalFolder.CreateFileAsync(TestFileName, CreationCollisionOption.ReplaceExisting);
        if (writeFile != null)
        {
            await using var writeStream = await writeFile.OpenStreamForWriteAsync();
            await using var updateWriter = new StreamWriter(writeStream);
            await updateWriter.WriteAsync(count.ToString());
        }

        readFile = await ApplicationData.Current.LocalFolder.GetFileAsync(TestFileName);
        if (readFile != null)
        {
            await using var readStream = await readFile.OpenStreamForReadAsync();
            using var reader = new StreamReader(readStream);
            var line = await reader.ReadLineAsync();
            Console.WriteLine($"Next launch value will be: {line}");
            System.Diagnostics.Debug.WriteLine($"Next launch value will be: {line}");
        }
        
        #if BROWSERWASM
        if (WasmInterop.IsIdbfsEnabled())
        {
            Console.WriteLine("Idbfs enabled");
            System.Diagnostics.Debug.WriteLine("Idbfs enabled");
        }
        else
        {
            Console.WriteLine("Idbfs NOT enabled");
            System.Diagnostics.Debug.WriteLine("Idbfs NOT enabled");
        }
#endif
    }
}
