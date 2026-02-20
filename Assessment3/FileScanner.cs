using System.Text.RegularExpressions;
using System.Threading.Channels;

namespace Assessment3;

//I had two first instincts writing my strategy
//1: Parallel.ForEach... is the obvious approach for simplicity sake.
//2: Leet Code style problems like this often require the ability to handle large data sets and for that I want to use
//a Channel pipeline to limit the memory footprint
//
//This solution appears to work but is not fully tested and has non-existent error handling. It needs more but I'm tuckered out for now!
public class FileScanner(FileScanner.FileScannerTasks tasks, int? workerCount = null)
{
    private readonly int _workerCount = workerCount ?? Environment.ProcessorCount;
    
    public async Task<SearchMetrics> RunAsync(string sourceDir, string destFile, string searchTerm)
    {
        var metrics = new SearchMetrics();
        //Bound task queues to handle very large numbers of files with minimal memory footprint to prevent OOM
        //The bounds are a best guess for now - we don't know the data profile at this point
        var fileQueue = Channel.CreateBounded<string>(100);
        var resultsQueue = Channel.CreateBounded<string>(1000);

        //Find the files
        var producerTask = tasks.ProduceFilesAsync(sourceDir, fileQueue.Writer);
        //Process the files and update metrics
        var workerTasks = tasks.StartWorkersAsync(fileQueue.Reader, resultsQueue.Writer, searchTerm, _workerCount, metrics);
        //Aggregate the matching lines into a file
        var writerTask = tasks.WriteResultsAsync(destFile, resultsQueue.Reader);

        await producerTask;
        await workerTasks;
        
        resultsQueue.Writer.Complete();
        await writerTask;

        return metrics;
    }
    
    //Thread-safe aggregation of metrics
    public class SearchMetrics
    {
        private long _totalFiles;
        private long _totalLinesFound;
        private long _totalOccurrences;

        public long TotalFiles => Interlocked.Read(ref _totalFiles);
        public long TotalLinesFound => Interlocked.Read(ref _totalLinesFound);
        public long TotalOccurrences => Interlocked.Read(ref _totalOccurrences);

        public void IncrementFiles() => Interlocked.Increment(ref _totalFiles);

        public void AddMatch(int count)
        {
            Interlocked.Add(ref _totalOccurrences, count);
            Interlocked.Increment(ref _totalLinesFound);
        }
    }

    //Class has members which can be static but are intentionally not marked as such primarily for testing purposes
    public class FileOperations
    {
        public IEnumerable<string> EnumerateFiles(string path) => Directory.EnumerateFiles(path);
        public IAsyncEnumerable<string> ReadLinesAsync(string path) => File.ReadLinesAsync(path);
    
        public async Task WriteAllLinesAsync(string path, IAsyncEnumerable<string> lines)
        {
            await using var streamWriter = new StreamWriter(path);
            await foreach (var line in lines)
            {
                await streamWriter.WriteLineAsync(line);
            }
        }
    }
    
    public class FileScannerTasks(FileOperations fileOps)
    {
        public async Task ProduceFilesAsync(string sourceDir, ChannelWriter<string> output)
        {
            foreach (var file in fileOps.EnumerateFiles(sourceDir))
            {
                await output.WriteAsync(file);
            }
            output.Complete();
        }

        public async Task StartWorkersAsync(ChannelReader<string> input, ChannelWriter<string> output, string searchTerm, int workerCount, SearchMetrics metrics)
        {
            var workers = Enumerable.Range(0, workerCount).Select(async _ =>
            {
                await foreach (var path in input.ReadAllAsync())
                {
                    metrics.IncrementFiles();

                    await foreach (var line in fileOps.ReadLinesAsync(path))
                    {
                        var count = Regex.Count(line, Regex.Escape(searchTerm));
                        if (count <= 0) continue;
                        metrics.AddMatch(count);
                        await output.WriteAsync($"{Path.GetFileName(path)}: {line}");
                    }
                }
            });

            await Task.WhenAll(workers);
        }

        public async Task WriteResultsAsync(string destFile, ChannelReader<string> input)
        {
            await fileOps.WriteAllLinesAsync(destFile, input.ReadAllAsync());
        }
    }
}