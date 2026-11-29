using System.IO;
using System.Text.Json;
using Python.Runtime;
using SistemaPatentesCIF.models;
using SistemaPatentesCIF.utils;

namespace SistemaPatentesCIF.services
{
    public static class AlprEngine
    {
        private static bool _isInitialized = false;

        public static bool GetStatus()
        {
            return _isInitialized;
        }

        public static void Initialize()
        {
            _isInitialized = PythonEngine.IsInitialized;
        }

        public static ALPRResult StartEngine(string filename)
        {
            try
            {
                // Asumir que el runtime de Python fue configurado e inicializado en el inicio de la aplicación.
                if (!_isInitialized)
                {
                    AlfredLogger.Info(
                        "AlprEngine.cs",
                        "Python runtime no inicializado. "
                            + "Configure Runtime.PythonDLL y llame "
                            + "a PythonEngine.Initialize() en App.OnStartup."
                    );
                    AlfredLogger.Warning(
                        "AlprEngine.cs",
                        "Python runtime no inicializado. Configure Runtime.PythonDLL y llame a PythonEngine.Initialize() en App.OnStartup."
                    );
                    return new ALPRResult { Success = false, Plates = null };
                }

                AlfredLogger.Info(
                    "AlprEngine.cs",
                    $"Usando Python.NET inicializado. Procesando archivo {filename}"
                );
                using (Py.GIL())
                {
                    dynamic sys = Py.Import("sys");
                    // Agregar la ruta del script al sys.path
                    string scriptsPath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "scripts"
                    );
                    sys.path.append(scriptsPath);
                    // Importar el script de Python para hacer la llamada al engine de ALPR
                    dynamic alpr = Py.Import("script_alpr");
                    // Llamar a la función detect_plate del script de Python y luego
                    // deserializar el resultado JSON a un objeto ALPRResult
                    string alprJson = alpr.detect_plate(filename);
                    ALPRResult? res = JsonSerializer.Deserialize<ALPRResult>(alprJson);
                    AlfredLogger.Info("AlprEngine.cs", $"Resultado de ALPR: {res?.Msg}");
                    if (res != null && res.Plates != null)
                    {
                        foreach (var plate in res.Plates)
                        {
                            AlfredLogger.Info(
                                "AlprEngine.cs",
                                $"Placa: {plate.Text}, "
                                    + $"Confianza: {plate.Confidence}, "
                                    + $"Región: {plate.Region}, "
                                    + $"Confianza de Región: {plate.RegionConfidence}"
                            );
                        }
                        return res;
                    }
                }
            }
            catch (Exception ex)
            {
                AlfredLogger.Error("AlprEngine.cs", ex);
            }
            return new ALPRResult { Success = false, Plates = null };
        }
    }
}
