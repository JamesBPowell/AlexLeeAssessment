using Assessment3;
using Xunit.Abstractions;

namespace Assessment3Test;

//Acceptance Criteria did not specify the creation of unit tests but I have made this one to at least test my function works
public class FileScannerTest(ITestOutputHelper testOutputHelper)
{
    [Fact]
    public async Task ScanTest()
    {
        //I would normally use dependency injection but for brevity sake I am constructing manually
        var fileOps = new FileScanner.FileOperations();
        var fileScannerTasks = new FileScanner.FileScannerTasks(fileOps);
        var fileScanner = new FileScanner(fileScannerTasks);
        var result = await fileScanner.RunAsync("TestFiles", "metrics.txt", "alex");
        testOutputHelper.WriteLine("Total Files: " + result.TotalFiles);
        testOutputHelper.WriteLine("Total Lines Found: " + result.TotalLinesFound);
        testOutputHelper.WriteLine("Total Occurrences: " + result.TotalOccurrences);
    }
}