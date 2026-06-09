using TickerQ.Utilities.Base;
using TickerQ.Utilities.Enums;

namespace TickerQTest;

public class MyJob
{
    [TickerFunction(
        "daily-report",
        cronExpression: "*/10 * * * *",    
        taskPriority: TickerTaskPriority.High,
        maxConcurrency: 2
    )]
    public async Task SendWelcome(
        TickerFunctionContext context,
        CancellationToken cancellationToken
    )
    {
        Console.WriteLine($"Job {context.Id} executed");
    }

    [TickerFunction(
        "send4",
        cronExpression: "*/2 * * * *",     
        taskPriority: TickerTaskPriority.LongRunning,
        maxConcurrency: 2
    )]
    public async Task SendWelcome2(
        TickerFunctionContext context,
        CancellationToken cancellationToken
    )
    {
        //Thread.Sleep(1000000);
        Console.WriteLine($"Job {context.Id} executed");
    }
}