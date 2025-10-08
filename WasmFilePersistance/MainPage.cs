using System.Linq;
using Path = System.IO.Path;

namespace WasmFilePersistance;

public sealed partial class MainPage : Page
{
    private const string TestFileName = "test.txt";
    private readonly TextBlock _fileTextBlock;
    
    private readonly TextBlock _cookieTextBlock;
    
    public MainPage()
    {
        this
            .Background(ThemeResource.Get<Brush>("ApplicationPageBackgroundThemeBrush"))
            .Content(new StackPanel()
                .VerticalAlignment(VerticalAlignment.Center)
                .HorizontalAlignment(HorizontalAlignment.Center)
                .Children(
                    new TextBlock()
                        .Name(out _fileTextBlock)
                        .Text("File value will be here"),
                    new TextBlock()
                        .Name(out _cookieTextBlock)
                        .Text("Cookie value will be here")
                ));

        Loaded += OnMainPageLoaded;
    }

    private async void OnMainPageLoaded(object sender, RoutedEventArgs e)
    {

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

        await UpdateCookieValue();
        
#endif
        
        await UpdateFileValue();
    }
    
    private async Task UpdateFileValue()
    {
        Console.WriteLine("UpdateFileValue: ENTER");
        var count = 0;
        var files = await ApplicationData.Current.LocalFolder.GetFilesAsync();
        if (files.All(f => f.Name != TestFileName))
        {
            Console.WriteLine("TUpdateFileValue: est file not found");
            System.Diagnostics.Debug.WriteLine("UpdateFileValue: Test file not found");
            var file = await ApplicationData.Current.LocalFolder.CreateFileAsync(TestFileName, CreationCollisionOption.ReplaceExisting);
            await using var stream = await file.OpenStreamForWriteAsync();
            await using var writer = new StreamWriter(stream);
            await writer.WriteAsync(count.ToString());
            Console.WriteLine("UpdateFileValue: File Created");
        }
        
        Console.WriteLine("UpdateFileValue: A");
        var readFile = await ApplicationData.Current.LocalFolder.GetFileAsync(TestFileName);
        Console.WriteLine($"Read file: {readFile?.Path}");
        if (readFile != null)
        {
            
            await using var readStream = await readFile.OpenStreamForReadAsync();
            using var reader = new StreamReader(readStream);
            var line = await reader.ReadLineAsync();
            count = int.Parse(line);
            _fileTextBlock.Text = $"File content: [{line}]";
        }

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
            _fileTextBlock.Text += $", next launch value should be: {line}";
        }
        
    }

    #if BROWSERWASM
    private async Task UpdateCookieValue()
    {
        if (!WasmInterop.TryGetCookie("AppLoadCycles", out var cookieValue))
            cookieValue = "0";

        var count = int.Parse(cookieValue);
        WasmInterop.SetCookie("AppLoadCycles", (++count).ToString());
        var success = WasmInterop.TryGetCookie("AppLoadCycles", out var nextCookieValue);
        if (!success)
            throw new Exception("Failed to get cookie value");
        
        _cookieTextBlock.Text = $"Cookie: AppLoadCycles=[{cookieValue}], next launch should be: {nextCookieValue}";
    }
    #endif
}
