
using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public class MyTools
{
    [McpServerTool]
    [Description("Returns a greeting for the supplied name.")]
    public string SayHello(
        [Description("The name of the person to greet")]
        string name)
    {
        return $"Hello {name}! Welcome to my HTTP MCP Server.";
    }

    [McpServerTool]
    [Description("Returns Hello, world.")]
    public string SayHelloWorld()
    {
        return "Hello, world!";
    }

    [McpServerTool]
    [Description("Adds two numbers and returns their sum.")]
    public int AddTwoNumbers(
        [Description("The first number")]
        int firstNumber,
        [Description("The second number")]
        int secondNumber)
    {
        return firstNumber + secondNumber;
    }
}

