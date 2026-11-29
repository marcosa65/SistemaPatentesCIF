using System.Diagnostics;

namespace SistemaPatentesCIF.utils;

public static class AlfredLogger
{
    public static void Info(string source, string message)
    {

        Log("INFO", source, message);

        Debug.WriteLine(
            "---- Validado por Alfred 🚔🦇 ----\n");
    }

    public static void Warning(string source, string message)
    {

        Log("WARNING", source, message);

        Debug.WriteLine(
            "---- Advertencia detectada por Alfred 🚔🦇 ----\n");
    }

    public static void Error(string source, string message)
    {
       
        Log("ERROR", source, message);

        Debug.WriteLine(
            "---- Error reportado a Alfred 🚔🦇 ----\n");
    }

    public static void Error(string source, Exception ex)
    {
       
        Log("ERROR", source, ex.Message);

        Debug.WriteLine(ex);

        Debug.WriteLine(
            "---- Excepción investigada por Alfred 🚔🦇 ----\n");
    }

    private static void Log(string level, string source, string message)
    {
        Debug.WriteLine(
            $"\n🦇 [{DateTime.Now:HH:mm:ss}] [{level}] [{source}] {message}");
    }

}
